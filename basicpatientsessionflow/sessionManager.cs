//Session Manager (state machine across steps)

using System;
using System.IO;
using UnityEngine;

public enum SessionState
{
    Start,
    Calibration,
    Test,
    End
}

public class SessionManager : MonoBehaviour
{
    public SessionState state = SessionState.Start;
    public string patientId = "patient_001";
    private string sessionFolder;
    private string logPath;

    void Start()
    {
        string ts = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
        sessionFolder = Path.Combine(Application.persistentDataPath, "Sessions", patientId + "_" + ts);
        Directory.CreateDirectory(sessionFolder);
        logPath = Path.Combine(sessionFolder, "session_log.csv");
        File.WriteAllText(logPath, "time,state,event,data\n");

        LogEvent("Start", "Session initialized");
    }

    void Update()
    {
        switch (state)
        {
            case SessionState.Start:
                // Show welcome UI
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    LogEvent("Start", "Proceed to calibration");
                    state = SessionState.Calibration;
                }
                break;

            case SessionState.Calibration:
                // Here you would run CalibrationManager
                if (Input.GetKeyDown(KeyCode.C))
                {
                    LogEvent("Calibration", "Calibration complete");
                    state = SessionState.Test;
                }
                break;

            case SessionState.Test:
                // Run test tasks
                if (Input.GetKeyDown(KeyCode.T))
                {
                    LogEvent("Test", "Test complete");
                    state = SessionState.End;
                }
                break;

            case SessionState.End:
                // Show summary
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    LogEvent("End", "Session finished");
                    Application.Quit();
                }
                break;
        }
    }

    void LogEvent(string phase, string data)
    {
        string line = $"{DateTime.UtcNow:o},{state},{phase},{data}\n";
        File.AppendAllText(logPath, line);
    }
}
