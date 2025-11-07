
//Unity C# script: EyeTrackingFileLogger

using System;
using System.IO;
using UnityEngine;
using UnityEngine.XR;

public class EyeTrackingFileLogger : MonoBehaviour
{
    public string filePrefix = "eye_log";
    public float sampleRateHz = 90f;

    private InputDevice hmd;
    private StreamWriter writer;
    private float nextSampleTime;

    void Start()
    {
        hmd = InputDevices.GetDeviceAtXRNode(XRNode.Head);

        string folder = Path.Combine(Application.persistentDataPath, "EyeLogs");
        Directory.CreateDirectory(folder);
        string ts = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
        string path = Path.Combine(folder, $"{filePrefix}_{ts}.csv");

        writer = new StreamWriter(path);
        writer.WriteLine("time_utc,time_unity,hasEyes,leftOpen,rightOpen,hasFix,fixX,fixY,fixZ,hasGaze,gazeX,gazeY,gazeZ");
    }

    void Update()
    {
        if (Time.unscaledTime < nextSampleTime) return;
        nextSampleTime = Time.unscaledTime + (1f / Mathf.Max(1f, sampleRateHz));

        Eyes eyes;
        bool hasEyes = hmd.TryGetFeatureValue(CommonUsages.eyesData, out eyes);

        float leftOpen = -1f, rightOpen = -1f;
        Vector3 fixation = Vector3.zero;
        bool hasFix = false;
        Vector3 gazeDir = Vector3.zero;
        bool hasGaze = false;

        if (hasEyes)
        {
            float tmp;
            if (eyes.TryGetLeftEyeOpenAmount(out tmp)) leftOpen = tmp;
            if (eyes.TryGetRightEyeOpenAmount(out tmp)) rightOpen = tmp;
            hasFix = eyes.TryGetFixationPoint(out fixation);
            hasGaze = eyes.TryGetGazeDirection(out gazeDir);
        }

        string line = string.Format(
            "{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12}",
            DateTime.UtcNow.ToString("o"),
            Time.unscaledTime,
            hasEyes ? 1 : 0,
            leftOpen, rightOpen,
            hasFix ? 1 : 0,
            fixation.x, fixation.y, fixation.z,
            hasGaze ? 1 : 0,
            gazeDir.x, gazeDir.y, gazeDir.z
        );

        writer.WriteLine(line);
    }

    void OnDestroy()
    {
        writer?.Flush();
        writer?.Close();
    }
}
