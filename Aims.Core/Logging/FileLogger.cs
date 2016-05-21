using System;
using System.IO;

namespace Aims.Core
{
    public class FileLogger :ILogger
    {
        private string logFilename;
        private string baseDir;

        public string LogFilename
        {
            get { return logFilename; }
        }

        public string BaseDir
        {
            get { return baseDir; }
        }

        public FileLogger()
        {
            baseDir = AppDomain.CurrentDomain.BaseDirectory +
               AppDomain.CurrentDomain.RelativeSearchPath + "\\Logs\\";
        }

        public void LogError(string message)
        {
            AppendLog($"{DateTime.Now} [ERROR]{message}");
        }

        public void LogException(Exception exception)
        {
            AppendLog($"{DateTime.Now} [EXCEPTION]{exception.StackTrace}");
        }

        public void Info(string message)
        {
            AppendLog($"{DateTime.Now} [INFO]{message}");
        }

        private void AppendLog(string message)
        {
            logFilename = baseDir + string.Format("LogFile-{0}.log", DateTime.Now.ToString("yyyyMMdd"));

        }

        private string GetLogFilePath()
        {
            try
            {
                if (File.Exists(logFilename))
                    return logFilename;
                else
                {
                    if (!TryCreateDirectory(baseDir))
                        return string.Empty;

                    FileStream fs = new FileStream(logFilename,
                          FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    fs.Close();
                }
                return logFilename;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        private bool TryCreateDirectory(string logPath)
        {
            try
            {
                int slashPos = logPath.Trim().LastIndexOf("\\");
                string directoryName = logPath.Trim().Substring(0, slashPos);

                if (!Directory.Exists(directoryName))
                    Directory.CreateDirectory(directoryName);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}