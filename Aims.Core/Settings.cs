using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Core
{
    public class Settings : SettingsBase<Settings>
    {
        public bool EnableSSL { get; private set; }

        public string BaseURL { get; private set; }

        public string TestEmailAddress { get; private set; }

        public bool RunJobsInProcess { get; private set; }

        public string Version { get; private set; }

        public string StorageFolder { get; private set; }

        public override void Initialize()
        {
            EnvironmentVariablePrefix = "AIMS_";
            EnableSSL = GetBool("EnableSSL");
            string value = GetString("BaseURL");
            if (!String.IsNullOrEmpty(value))
            {
                if (value.EndsWith("/"))
                    value = value.Substring(0, value.Length - 1);

                if (EnableSSL && value.StartsWith("http:"))
                    value = value.Replace("http:", "https:");
                else if (!EnableSSL && value.StartsWith("https:"))
                    value = value.Replace("https:", "http:");

                BaseURL = value;
            }

            TestEmailAddress = GetString("TestEmailAddress");
            RunJobsInProcess = GetBool("RunJobsInProcess", true);
            Version = FileVersionInfo.GetVersionInfo(typeof(Settings).Assembly.Location).ProductVersion;
            StorageFolder = GetString("StorageFolder");
        }
    }
}
