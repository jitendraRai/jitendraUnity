#This script ingests session logs and prints a structured summary.

import os
import csv
from datetime import datetime

SESSION_DIR = "" #os.path.expanduser("~/AppData/LocalLow/Company/Product/Sessions")  # adjust path

def load_session_log(path):
    events = []
    with open(path, newline="") as f:
        reader = csv.DictReader(f)
        for row in reader:
            events.append(row)
    return events

def summarize_session(events):
    print("\nSession Summary")
    print("-" * 40)
    start_time = events[0]["time"] if events else "N/A"
    end_time = events[-1]["time"] if events else "N/A"
    print(f"Start: {start_time}")
    print(f"End:   {end_time}")
    phases = set(e["state"] for e in events)
    print(f"Phases: {', '.join(phases)}")
    print("Events:")
    for e in events:
        print(f"  [{e['time']}] {e['state']} - {e['event']} - {e['data']}")

def main():
    # Find latest session
    if not os.path.exists(SESSION_DIR):
        print("No session directory found.")
        return
    all_logs = []
    for root, dirs, files in os.walk(SESSION_DIR):
        for f in files:
            if f.endswith(".csv"):
                all_logs.append(os.path.join(root, f))
    if not all_logs:
        print("No logs found.")
        return
    latest = max(all_logs, key=os.path.getmtime)
    print(f"Loading {latest}")
    events = load_session_log(latest)
    summarize_session(events)

if __name__ == "__main__":
    main()
