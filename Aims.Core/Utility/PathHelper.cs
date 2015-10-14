
namespace Aims.Utility
{
    using System;
    using System.IO;

    internal static class PathHelper
    {
        private const string DATA_DIRECTORY = "|DataDirectory|";

        public static string ExpandPath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return path;
            }

            if (!path.StartsWith(DATA_DIRECTORY, StringComparison.OrdinalIgnoreCase))
            {
                return Path.GetFullPath(path);
            }

            string dataDirectory = GetDataDirectory();
            int length = DATA_DIRECTORY.Length;

            if (path.Length <= length)
            {
                return dataDirectory;
            }

            string relativePath = path.Substring(length);
            char c = relativePath[0];

            if (c == Path.DirectorySeparatorChar || c == Path.AltDirectorySeparatorChar)
            {
                relativePath = relativePath.Substring(1);
            }

            string fullPath = Path.Combine(dataDirectory, relativePath);
            fullPath = Path.GetFullPath(fullPath);

            return fullPath;
        }

        public static string GetDataDirectory()
        {
            var dataDirectory = AppDomain.CurrentDomain.GetData("DataDirectory") as string;
            if (string.IsNullOrEmpty(dataDirectory))
            {
                dataDirectory = AppDomain.CurrentDomain.BaseDirectory;
            }

            return Path.GetFullPath(dataDirectory);
        }
    }
}