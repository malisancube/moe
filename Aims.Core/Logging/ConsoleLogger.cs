using System;
using System.Diagnostics;

namespace Aims.Core
{
    public class ConsoleLogger : ILogger
    {
        public ConsoleLogger()
        {
            Trace.Listeners.Add(new TextWriterTraceListener(Console.Out));
        }

        public void LogInfo(string message)
        {
            Trace.WriteLine("[INFO] {0}", message);
        }

        public void LogError(string message)
        {
            Trace.WriteLine("[ERROR] {0}", message);
        }

        public void LogException(Exception exception)
        {
            Trace.WriteLine($"[EXCEPTION] {exception.Message}.\n[STACKTRACE] {exception.StackTrace}");
        }

        public void Info(string message)
        {
            Trace.WriteLine("[INFO] {0}", message);
        }
    }
}