namespace Aims.Core.FormatParsers
{
    #region References

    using System;
    using System.Text.RegularExpressions;
    using DateTimeExtensions;

    #endregion

    [Priority(60)]
    public class MonthFormatParser : MonthRelationFormatParser
    {
        private static readonly Regex _parser =
            new Regex(string.Format(@"^\s*(?<month>{0})\s*$", Helper.GetMonthNames()), RegexOptions.IgnoreCase);

        public override DateTimeRange Parse(string content, DateTime now)
        {
            var m = _parser.Match(content);
            if (!m.Success)
            {
                return null;
            }

            var month = Helper.GetMonthNumber(m.Groups["month"].Value);
            var relation = now.Month > month ? "last" : "this";
            return FromMonthRelation(relation, month, now);
        }
    }
}