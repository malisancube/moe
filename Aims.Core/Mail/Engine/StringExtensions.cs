
namespace RazorSharpEmail
{
    using System;

    internal static class StringExtensions
    {
        public static string FormatWith(this string value, params object[] values)
        {
            return string.Format(value, values);
        }

        public static string RemoveLineFeeds(this string value)
        {
            return value.Replace("\r\n", " ").Replace("\r", " ").Replace("\n", " ");
        }
    }
}