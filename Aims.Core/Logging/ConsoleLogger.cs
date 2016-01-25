using System;

namespace Aims.Core
{
    public class ConsoleLogger : ILogger
    {
        public void Info(string message)
        {
            Console.WriteLine("[ERROR] {0}", message);
        }

        public void LogError(string message)
        {
            Console.WriteLine("[ERROR] {0}", message);
        }

        public void LogException(Exception exception)
        {
            Console.WriteLine("[EXCEPTION] {0}.\n[STACKTRACE] {1}", exception.Message, exception.StackTrace);
        }

        public void Info(string message)
        {
            Trace.WriteLine("[INFO] {0}", message);
        }
    }
}