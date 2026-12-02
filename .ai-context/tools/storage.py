"""tMemory storage operations; explicit imports, no shared namespace."""
from __future__ import annotations

from contextlib import contextmanager
from pathlib import Path
import argparse
import datetime as dt
import hashlib
import json
import os
import tempfile
import time
from constants import (
    ACTOR_ID, BACKUP_EXT, CANONICAL_INTERNAL, CONFLICT_NAMES, DEFAULT_ROOT_FILES, DONE_MARK,
    LEGACY_BACKUP_EXT, LOCK_WAIT_SECONDS, ROOT_FILES_MAX, ROOT_FILE_NAME,
)
from retention import (
    trim_oldest,
)

def utc_now():
    return dt.datetime.now(dt.timezone.utc).astimezone().isoformat(timespec="seconds")


def emit(**data):
    print(json.dumps(data, ensure_ascii=False, indent=2))


def digest(data: bytes):
    return hashlib.sha256(data).hexdigest()


def fail(code, message):
    raise MemoryErrorT(code, message)


class MemoryErrorT(Exception):
    def __init__(self, code, message):
        self.code, self.message = code, message
        super().__init__(message)


def root_of(s):
    root = Path(s).expanduser().resolve()
    if not root.is_dir():
        fail("INVALID_ROOT", f"Not a project directory: {root}")
    return root


def contextual(root):
    a = root / ".ai-context"
    if a.is_symlink() or (a.exists() and not a.is_dir()):
        fail("UNSAFE_PATH", ".ai-context must be a regular directory, not a symlink")
    return a


def safe_path(root, rel):
    """Never follow symlinked files or symlinked ancestors within the project."""
    if not isinstance(rel, str) or not rel or Path(rel).is_absolute() or "\\" in rel:
        fail("UNSAFE_PATH", f"Unsafe path: {rel!r}")
    parts = Path(rel).parts
    if ".." in parts or "." in parts or not parts:
        fail("UNSAFE_PATH", f"Traversal in path: {rel!r}")
    candidate = root
    for part in parts:
        candidate = candidate / part
        if candidate.is_symlink():
            fail("UNSAFE_PATH", f"Symlink rejected: {candidate}")
    if not candidate.resolve().is_relative_to(root.resolve()):
        fail("UNSAFE_PATH", f"Path escaped project: {rel}")
    return candidate


def valid_actor(value):
    return isinstance(value, str) and ACTOR_ID.fullmatch(value) is not None


def actor_arg(value):
    if not valid_actor(value):
        raise argparse.ArgumentTypeError("actor id must match [a-z0-9][a-z0-9._-]{0,39}")
    return value


def root_file_arg(value):
    if not isinstance(value, str) or ROOT_FILE_NAME.fullmatch(value) is None or ".." in value:
        raise argparse.ArgumentTypeError("root file must be a bare filename in the project root: [A-Za-z0-9][A-Za-z0-9._-]{0,63}")
    return value


def configured_root_files(root):
    """Default native root files plus optional names registered in TRACKED_FILES.json `native_root_files` (defaults never removed)."""
    cfg = load_json(mempath(root, "TRACKED_FILES.json"))
    extra = cfg.get("native_root_files", []) if isinstance(cfg, dict) else []
    if not isinstance(extra, list):
        fail("TRACKED_CONFIG", "native_root_files must be a list of names")
    extra = trim_oldest(extra, ROOT_FILES_MAX)
    names = list(DEFAULT_ROOT_FILES)
    for n in extra:
        if not isinstance(n, str) or ROOT_FILE_NAME.fullmatch(n) is None or ".." in n:
            fail("TRACKED_CONFIG", "Invalid native root file name in TRACKED_FILES.json")
        if n.casefold() in {x.casefold() for x in names}:
            fail("TRACKED_CONFIG", "Duplicate native root file name: " + n)
        names.append(n)
    return tuple(names)


def mempath(root, name):
    return safe_path(root, ".ai-context/" + name)


def internal_dirs(root):
    """Return actual case-preserved internal directories without following links."""
    base = contextual(root)
    if not base.exists():
        return []
    matches = []
    for child in base.iterdir():
        if child.name.casefold() != CANONICAL_INTERNAL.casefold():
            continue
        if child.is_symlink() or not child.is_dir():
            fail("UNSAFE_PATH", f"Internal memory path must be a regular directory: {child}")
        matches.append(child)
    if len(matches) > 1:
        names = ", ".join(sorted(p.name for p in matches))
        fail("MEMORY_DIR_CONFLICT", f"Both case variants exist: {names}; do not merge automatically")
    return matches


def internal_dir(root, write=False):
    matches = internal_dirs(root)
    if not matches:
        return mempath(root, CANONICAL_INTERNAL)
    active = matches[0]
    if write and active.name != CANONICAL_INTERNAL:
        fail("LEGACY_MEMORY_DIR", "Legacy .tMemory exists; run migrate-case before ordinary writes")
    return active


def internal_path(root, rel, write=False):
    if not isinstance(rel, str) or not rel or Path(rel).is_absolute() or "\\" in rel:
        fail("UNSAFE_PATH", f"Unsafe internal path: {rel!r}")
    base = internal_dir(root, write=write)
    return safe_path(root, ".ai-context/" + base.name + "/" + rel)


def tree_fingerprint(folder):
    """Hash names and bytes for migration evidence; reject links and non-files."""
    if folder.is_symlink() or not folder.is_dir():
        fail("UNSAFE_PATH", f"Invalid migration source: {folder}")
    rows = []
    for cur, subdirs, filenames in os.walk(folder, followlinks=False):
        current = Path(cur)
        for name in subdirs:
            path = current / name
            if path.is_symlink():
                fail("UNSAFE_PATH", f"Symlink in internal memory: {path}")
        for name in filenames:
            path = current / name
            if path.is_symlink() or not path.is_file():
                fail("UNSAFE_PATH", f"Unsafe internal memory file: {path}")
            rel = path.relative_to(folder).as_posix()
            rows.append((rel, digest(path.read_bytes())))
    rows.sort()
    payload = "".join(f"{name}\0{sha}\n" for name, sha in rows).encode("utf-8")
    return digest(payload), len(rows)


def read_bytes(path):
    if path.is_symlink():
        fail("UNSAFE_PATH", f"Symlink: {path}")
    if not path.exists():
        return None
    if not path.is_file():
        fail("UNSAFE_PATH", f"Not a regular file: {path}")
    return path.read_bytes()


def hash_of(path):
    data = read_bytes(path)
    return digest(data) if data is not None else None


def read_utf8(path):
    raw = read_bytes(path)
    if raw is None:
        return None
    try:
        return raw.decode("utf-8")
    except UnicodeDecodeError:
        fail("INVALID_UTF8", f"Not UTF-8: {path}")


def load_json(path):
    text = read_utf8(path)
    if text is None:
        return None
    try:
        # Windows PowerShell 5.1 `Out-File -Encoding utf8` writes a BOM; tolerate it.
        return json.loads(text.lstrip("﻿"))
    except ValueError as e:
        fail("INVALID_JSON", f"{path}: {e}")


def jbytes(obj):
    return (json.dumps(obj, ensure_ascii=False, indent=2, sort_keys=True) + "\n").encode("utf-8")


def replace_with_retry(src, dst, attempts=8, delay=0.15):
    """os.replace; on Windows a sync client/antivirus may hold the target briefly (PermissionError)."""
    for i in range(attempts):
        try:
            os.replace(src, dst)
            return
        except PermissionError:
            if os.name != "nt" or i == attempts - 1:
                raise
            time.sleep(delay * (i + 1))


def atomic(path, data: bytes):
    """Atomic replacement per file only, not a distributed transaction."""
    if path.is_symlink():
        fail("UNSAFE_PATH", f"Target symlink: {path}")
    path.parent.mkdir(parents=True, exist_ok=True)
    fd, tmp = tempfile.mkstemp(prefix=".tmemory-", dir=path.parent)
    try:
        with os.fdopen(fd, "wb") as f:
            f.write(data)
            f.flush()
            os.fsync(f.fileno())
        replace_with_retry(tmp, path)
        sync_dir(path.parent)
    finally:
        if os.path.exists(tmp):
            os.unlink(tmp)


def sync_dir(path):
    if os.name != "posix":
        return
    try:
        fd = os.open(path, os.O_RDONLY)
        try:
            os.fsync(fd)
        finally:
            os.close(fd)
    except OSError:
        pass


def lock_path(root):
    """Machine-local lock file outside the sync folder, so sync providers never replicate it."""
    base = Path(os.environ.get("LOCALAPPDATA") or tempfile.gettempdir()) / "tmemory-locks"
    return base / ("cm-lck-" + hashlib.sha256(str(Path(root).resolve()).encode("utf-8")).hexdigest()[:16] + ".bak")


@contextmanager
def exclusive_commit_lock(root, token):
    """Best-effort local race protection; NOT a cross-machine or cross-sync-provider lock."""
    path = lock_path(root)
    path.parent.mkdir(parents=True, exist_ok=True)
    deadline = time.monotonic() + LOCK_WAIT_SECONDS
    while True:
        try:
            fd = os.open(path, os.O_CREAT | os.O_EXCL | os.O_WRONLY, 0o600)
            break
        except FileExistsError:
            if time.monotonic() >= deadline:
                try:
                    owner = path.read_text(encoding="utf-8")
                except OSError:
                    owner = "unreadable"
                fail("LOCKED", f"Commit lock still held after {LOCK_WAIT_SECONDS}s; verify no active writer before manual cleanup: {owner}")
            time.sleep(0.5)
    try:
        with os.fdopen(fd, "w", encoding="utf-8") as f:
            f.write(json.dumps({"token": token, "pid": os.getpid(), "created_at": utc_now()}))
            f.flush()
            os.fsync(f.fileno())
        yield
    finally:
        for _ in range(20):  # Windows sync/AV scanners can hold the just-written lock briefly; a leaked lock blocks every client
            try:
                path.unlink(missing_ok=True)
                break
            except OSError:
                time.sleep(0.1)


def detect_conflicts(root):
    # Name-only scan; never follow symlink directories.
    dirs = [root, contextual(root)]
    findings = []
    for folder in dirs:
        if not folder.exists():
            continue
        for cur, subdirs, filenames in os.walk(folder, followlinks=False):
            subdirs[:] = [s for s in subdirs if not (Path(cur)/s).is_symlink()]
            for name in filenames:
                if any(token in name.casefold() for token in CONFLICT_NAMES):
                    findings.append(str((Path(cur)/name).relative_to(root)))
            # Inspect only bounded project memory tree (and root file names).
            if folder == root:
                subdirs[:] = []
            else:
                subdirs[:] = [s for s in subdirs if s.casefold() != CANONICAL_INTERNAL.casefold()]
    return sorted(set(findings))


def transaction_dirs(root):
    txnroot = internal_path(root, "transactions")
    if not txnroot.exists():
        return []
    if txnroot.is_symlink():
        fail("UNSAFE_PATH", "Symlink transactions dir")
    return sorted(p for p in txnroot.iterdir() if p.is_dir() and not p.is_symlink())


def backup_file(txn, name):
    """Before-image of `name` in a transaction folder (.bk, else legacy .bak)."""
    new = txn / (name + BACKUP_EXT)
    return new if new.is_file() else txn / (name + LEGACY_BACKUP_EXT)


def before_image(root, txn, name, oldhash):
    return backup_file(txn, name)


def drop_backups(txn):
    """Finished transactions keep no before-images; the journal (hashes) and DONE marker stay."""
    for f in txn.iterdir():
        if f.suffix in (BACKUP_EXT, LEGACY_BACKUP_EXT):
            try:
                f.unlink()
            except OSError:
                pass  # a leftover backup is harmless; never fail a verified commit over it


def unfinished(root, legacy_done=None):
    """Names of unfinished transactions; folders finished before 2.4.0 are appended to legacy_done for backfill."""
    result = []
    for folder in transaction_dirs(root):
        if (folder / DONE_MARK).is_file():
            continue
        journal = load_json(folder / "journal.json")
        if not isinstance(journal, dict) or journal.get("status") not in ("COMMITTED", "RECOVERED"):
            result.append(folder.name)
        elif legacy_done is not None:
            legacy_done.append(folder)
    return result


def history_sources(root, name):
    """Current text only; tMemory keeps no history/ archive."""
    yield name, read_utf8(mempath(root, name)) or ""
