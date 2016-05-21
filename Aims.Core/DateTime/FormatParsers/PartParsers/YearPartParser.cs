namespace Aims.Core.FormatParsers.PartParsers
{
    #region References

    using System;
    using System.Text.RegularExpressions;
    using DateTimeExtensions;

    #endregion

    [Priority(70)]
    public class YearPartParser : IPartParser
    {
        private static readonly Regex _parser = new Regex(@"\G(?<year>\d{4})");

        public Regex Regex
        {
            get { return _parser; }
        }

        public DateTime? Parse(Match match, DateTime now, bool isUpperLimit)
        {
            var year = int.Parse(match.Groups["year"].Value);
            return isUpperLimit ? now.ChangeYear(year).EndOfYear() : now.ChangeYear(year).StartOfYear();
        }
    }
}