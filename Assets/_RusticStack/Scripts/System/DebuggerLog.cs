using UnityEngine;

namespace RusicStack.DebuggerLogs
{
    public class DebuggerLog
    {
        enum LogType
        {
            Info,
            Warning,
            Error
        }   
        bool EnableDebugging = false;

        void Log(string message, LogType type = LogType.Info){
            if (!EnableDebugging) return;
            string formattedMessage = FormatLogMessage(message, type);
            
            switch (type)
            {   
                case LogType.Info:
                    Debug.Log(formattedMessage);
                    break;
                case LogType.Warning:
                    Debug.LogWarning(formattedMessage);
                    break;
                case LogType.Error:
                    Debug.LogError(formattedMessage);
                    break;
            }
        }
        string FormatLogMessage(string message, LogType type = LogType.Info){
            return $"<color={GetColor(type)}>{message}</color>";
        }
        string GetColor(LogType type = LogType.Info){
            switch (type)
            {
                case LogType.Info:
                    return "white";
                case LogType.Warning:
                    return "yellow";
                case LogType.Error:
                    return "red";
            }
            return "white";
        }
        
        public void LogInfo(string message){
            Log(message, LogType.Info);
        }

        public void LogWarning(string message){
            Log(message, LogType.Warning);
        }

        public void LogError(string message){
            Log(message, LogType.Error);
        }

        public DebuggerLog(){
            #if UNITY_EDITOR || DEVELOPMENT_BUILD
            EnableDebugging = true;
            #endif
        }
    }
}
