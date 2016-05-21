using System;
using System.Diagnostics;

namespace Aims.Core
{
    public class DebugLogger : ILogger
    {
        public void Info(string message)
        {
            Debug.WriteLine("[ERROR] {0}", message);
        }

        public void LogError(string message)
        {
            Debug.WriteLine("[ERROR] {0}", message);
        }

        public void LogException(Exception exception)
        {
            Debug.WriteLine("[EXCEPTION] {0}.\n[STACKTRACE] {1}", exception.Message, exception.StackTrace);
        }
    }
}