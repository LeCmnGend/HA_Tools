"""Proposal privacy scanning for tMemory."""

import re

PROPOSAL_KEYS = ("event_id", "updated_by", "work_log_entry", "handover_text", "state_patch", "open_problems_text")

# Pre-staging privacy gate (1.5.2). Detects TESTED patterns only; never a guarantee that no secret is present.
# Matched text is never returned: findings carry rule id, field path, line number and confidence class only.
PLACEHOLDER = re.compile(r"<[^<>]*>|\[redacted\]|redacted|\*{3,}|x{4,}|example|changeme|dummy|placeholder", re.I)
HIGH, LOW = "SECRET_BLOCKED", "REVIEW_REQUIRED"
PROFILE_DIRS_OK = ("public", "default")


def is_placeholder(value):
    v = value.strip()
    unquoted = v.strip("\"'`")
    candidates = {v, unquoted, unquoted.rstrip(".,;)").strip()}
    return any(c and PLACEHOLDER.fullmatch(c) for c in candidates)


def _clean_value(value):
    return value.strip().strip("\"'`").rstrip(".,;)").strip()


def _ok_bearer(m):
    v = m.group(1)
    return any(ch.isdigit() for ch in v) and not is_placeholder(v)


def _ok_uri(m):
    return not is_placeholder(m.group(1))


def _ok_password(m):
    v = _clean_value(m.group(2))
    if not v or is_placeholder(v):
        return False
    if m.group(1) == "=":
        return len(v) >= 3
    return len(v) >= 4 and not v.isalpha()  # "password: reset" is prose; "password: hunter2" is a value


def _ok_secret_assign(m):
    v = _clean_value(m.group(1))
    return len(v) >= 8 and not is_placeholder(v)


def _ok_profile(m):
    return m.group(1).casefold() not in PROFILE_DIRS_OK


def _always(m):
    return True


SECRET_RULES = (
    ("PEM_PRIVATE_KEY", HIGH, re.compile(r"-----BEGIN (?:[A-Z0-9]+ )*PRIVATE KEY(?: BLOCK)?-----"), _always),
    ("AWS_ACCESS_KEY_ID", HIGH, re.compile(r"\b(?:AKIA|ASIA|AGPA|AIDA|AROA|AIPA|ANPA|ANVA)[A-Z0-9]{16}\b"), _always),
    ("GITHUB_TOKEN", HIGH, re.compile(r"\b(?:gh[pousr]_[A-Za-z0-9]{36,255}|github_pat_[A-Za-z0-9_]{22,255})\b"), _always),
    ("ANTHROPIC_KEY", HIGH, re.compile(r"\bsk-ant-[A-Za-z0-9_-]{20,}"), _always),
    ("OPENAI_KEY", HIGH, re.compile(r"\bsk-(?:proj-|svcacct-|admin-)?(?=[A-Za-z0-9_-]*\d)[A-Za-z0-9_-]{20,}"), _always),
    ("SLACK_TOKEN", HIGH, re.compile(r"\b(?:xox[abprs]-[A-Za-z0-9-]{10,}|xapp-\d-[A-Za-z0-9-]{10,})"), _always),
    ("JWT_LIKE", HIGH, re.compile(r"\beyJ[A-Za-z0-9_-]{8,}\.[A-Za-z0-9_-]{8,}\.[A-Za-z0-9_-]{8,}"), _always),
    ("BEARER_TOKEN", HIGH, re.compile(r"\bBearer\s+([A-Za-z0-9._~+/=-]{16,})", re.I), _ok_bearer),
    ("CREDENTIAL_URI", HIGH, re.compile(r"\b[a-z][a-z0-9+.-]{1,20}://[^\s/:@<>]+:([^\s/@<>]+)@[^\s/<>]+", re.I), _ok_uri),
    ("PASSWORD_ASSIGN", LOW, re.compile(r"\b(?:password|passwd|pwd)[\"']?\s*([=:])\s*([^\s,;]+)", re.I), _ok_password),
    ("SECRET_ASSIGN", LOW, re.compile(r"\b[A-Za-z0-9_]*(?:TOKEN|SECRET|API_?KEY)[\"']?\s*=\s*([^\s,;]+)", re.I), _ok_secret_assign),
    ("MACHINE_PATH", LOW, re.compile(r"\b[A-Za-z]:[\\/]+Users[\\/]+([^\\/\s\"'<>|:*?%]+)[\\/]", re.I), _ok_profile),
    ("MACHINE_PATH", LOW, re.compile(r"(?<![A-Za-z0-9_.-])/(?:home|Users)/([^/\s\"'<>]+)/"), _ok_profile),
    ("PRIVATE_MARKER", LOW, re.compile(r"</?private\s*>", re.I), _always),
)


def _proposal_strings(path, v, top=True):
    """Yield (safe_field_path, string) for every persisted string; nested key names are scanned but never used in a path."""
    if isinstance(v, str):
        yield path, v
    elif isinstance(v, dict):
        for k, x in v.items():
            if top:
                yield from _proposal_strings(path + "." + str(k), x, False)  # state_patch keys are validated before this point
            else:
                if isinstance(k, str):
                    yield path + ".<key>", k
                yield from _proposal_strings(path + ".*", x, False)
    elif isinstance(v, (list, tuple)):
        for x in v:
            yield from _proposal_strings(path + "[]", x, False)


def scan_proposal(p):
    """Return findings [{rule_id, confidence_class, field_path, line}] for a validated proposal; empty = nothing detected."""
    found, seen = [], set()
    for key in PROPOSAL_KEYS:
        if key not in p:
            continue
        for path, text in _proposal_strings(key, p[key]):
            for rule_id, cls, rx, ok in SECRET_RULES:
                for m in rx.finditer(text):
                    if not ok(m):
                        continue
                    line = text.count("\n", 0, m.start()) + 1
                    sig = (rule_id, path, line)
                    if sig not in seen:
                        seen.add(sig)
                        found.append({"rule_id": rule_id, "confidence_class": "high" if cls == HIGH else "lower", "field_path": path, "line": line, "_cls": cls})
    found.sort(key=lambda f: (f["_cls"] != HIGH, f["field_path"], f["line"]))
    return found

# md-style gates (binding). Text checks only; matched text is never echoed.
ENTRY_STATUS = "PASS|PASS_WITH_EVIDENCE_LIMITATION|PARTIAL|FAILED|BLOCKED|REVIEW|NOT_CHECKED|OPEN|RESOLVED|IN_PROGRESS"
ENTRY_FORMAT = re.compile(r"^- \S.* \| (?:" + ENTRY_STATUS + r") \| did: .* \| ev: .* \| risk: .* \| next: .*$")
CORRECTION_FORMAT = re.compile(r"^- \S.* CORRECTION .* \| was: .* \| now: .* \| ev: .*$")


def has_non_english(text):
    """True when text holds a non-ASCII letter; typographic symbols (dash, arrow) pass."""
    return any(ch.isalpha() and ord(ch) > 127 for ch in text)


def entry_format_ok(entry):
    return bool(ENTRY_FORMAT.match(entry) or CORRECTION_FORMAT.match(entry))
