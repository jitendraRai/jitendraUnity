# Once Unity has produced CSV logs, you can use Python to load, inspect, and visualize them.
# Python script: analyze_eye_log.py

import csv
import os
from datetime import datetime
import matplotlib.pyplot as plt

LOG_DIR = "./EyeLogs"  # copy Unity logs here or point to persistentDataPath

def load_latest_log():
    files = [f for f in os.listdir(LOG_DIR) if f.endswith(".csv")]
    if not files:
        raise FileNotFoundError("No CSV logs found.")
    latest = max(files, key=lambda f: os.path.getmtime(os.path.join(LOG_DIR, f)))
    path = os.path.join(LOG_DIR, latest)
    print(f"Loading {path}")
    with open(path, newline="") as f:
        reader = csv.DictReader(f)
        rows = list(reader)
    return rows

def summarize(rows):
    print(f"Total samples: {len(rows)}")
    first = rows[0]["time_utc"]
    last = rows[-1]["time_utc"]
    print(f"Start: {first}, End: {last}")
    hasEyes = sum(int(r["hasEyes"]) for r in rows)
    print(f"Frames with eyes tracked: {hasEyes}")

def plot_gaze(rows):
    gx = [float(r["gazeX"]) for r in rows if r["hasGaze"] == "1"]
    gy = [float(r["gazeY"]) for r in rows if r["hasGaze"] == "1"]
    plt.scatter(gx, gy, s=2, alpha=0.5)
    plt.xlabel("Gaze X")
    plt.ylabel("Gaze Y")
    plt.title("Gaze direction scatter")
    plt.show()

def main():
    rows = load_latest_log()
    summarize(rows)
    plot_gaze(rows)

if __name__ == "__main__":
    main()
