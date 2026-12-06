"""Per ledger row since a date: wall min, active min, exit code, plan.
Usage: python -I scripts/health/session_time.py 2026-12-03T20:30 [cap_minutes=5]
Active = sum of gaps between consecutive transcript timestamps, each capped.
Reads only .work_dot_bat/session_ledger.json and the transcripts/logs."""
import json, re, sys
from datetime import datetime, timezone
from pathlib import Path

root = Path(__file__).resolve().parents[2]
since = datetime.fromisoformat(sys.argv[1]).astimezone()  # local time if naive
cap = float(sys.argv[2]) * 60 if len(sys.argv) > 2 else 300.0
slug = re.sub(r"[^A-Za-z0-9]", "-", str(root))
proj = Path.home() / ".claude" / "projects" / slug
glog = re.compile(r"^[IWEF](\d\d)(\d\d) (\d\d):(\d\d):(\d\d)")

def ts(s):
    return datetime.fromisoformat(s.replace("Z", "+00:00"))

def stamps(row):
    if row.get("reader") == "claude":
        f = proj / f"{row['sessionId']}.jsonl"
        if not f.exists():
            return None
        out = []
        for line in f.read_text(encoding="utf-8", errors="replace").splitlines():
            try:
                t = json.loads(line).get("timestamp")
            except ValueError:
                continue
            if t:
                out.append(ts(t).timestamp())
        return out
    f = root / ".work_dot_bat" / "logs" / f"{row['sessionName']}.log"
    if not f.exists():
        return None
    year = ts(row["startedAt"]).year
    out = []
    for line in f.read_text(encoding="utf-8", errors="replace").splitlines():
        m = glog.match(line)
        if m:
            mo, d, h, mi, s = map(int, m.groups())
            out.append(datetime(year, mo, d, h, mi, s).astimezone().timestamp())
    return out

def active(t):
    t = sorted(t)
    return sum(min(b - a, cap) for a, b in zip(t, t[1:])) / 60

tw = ta = 0.0
for r in json.loads((root / ".work_dot_bat" / "session_ledger.json").read_text()):
    if ts(r["startedAt"]) < since or "endedAt" not in r:
        continue
    wall = (ts(r["endedAt"]) - ts(r["startedAt"])).total_seconds() / 60
    t = stamps(r)
    tw += wall
    if t is None:
        act = "missing"
    else:
        a = active(t)
        ta += a
        act = f"{a:8.1f}"
    print(f"{wall:8.1f} wall {act:>8} active exit={r.get('exitCode')} {r['plan']}")
print(f"{tw:8.1f} wall {ta:8.1f} active (rows with transcripts only count toward active)")
