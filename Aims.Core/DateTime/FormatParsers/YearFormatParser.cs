namespace Aims.Core.FormatParsers
{
    #region References

    using System;
    using System.Text.RegularExpressions;
    using DateTimeExtensions;

    #endregion

    [Priority(80)]
    public class YearFormatParser : IFormatParser
    {
        private static readonly Regex _parser = new Regex(@"^\s*(?<year>\d{4})\s*$");

        public DateTimeRange Parse(string content, DateTime now)
        {
            var m = _parser.Match(content);
            if (!m.Success)
            {
                return null;
            }

            var year = int.Parse(m.Groups["year"].Value);
            return new DateTimeRange(now.ChangeYear(year).StartOfYear(), now.ChangeYear(year).EndOfYear());
        }
    }
}