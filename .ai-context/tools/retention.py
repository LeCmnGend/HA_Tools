"""Lossless retention and active-log sizing."""

TRIM_FRACTION = 0.30

def trim_oldest(items, limit):
    """Compatibility helper: retain every tracked path and native instruction file."""
    return items


def trim_entries(text, limit):
    """Over `limit` `- ` entries => drop the oldest so limit-30% remain (500 -> 350); headings and other lines stay.
    Dropped entries are not archived."""
    lines = text.split("\n")
    idx = [i for i, ln in enumerate(lines) if ln.startswith("- ")]
    if len(idx) <= limit:
        return text
    drop = set(idx[:len(idx) - (limit - int(limit * TRIM_FRACTION))])
    return "\n".join(ln for i, ln in enumerate(lines) if i not in drop)


def persist_trim(root):
    """Compatibility helper: snapshot must never remove tracked configuration."""
    return []


