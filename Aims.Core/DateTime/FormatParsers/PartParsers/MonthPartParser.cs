namespace Aims.Core.FormatParsers.PartParsers
{
    #region References

    using System;
    using System.Text.RegularExpressions;

    #endregion

    [Priority(40)]
    public class MonthPartParser : MonthRelationPartParser
    {
        private static readonly Regex _parser = new Regex(string.Format(@"\G(?<month>{0})", Helper.GetMonthNames()),
            RegexOptions.IgnoreCase);

        public override Regex Regex
        {
            get { return _parser; }
        }

        public override DateTime? Parse(Match match, DateTime now, bool isUpperLimit)
        {
            var month = Helper.GetMonthNumber(match.Groups["month"].Value);
            var relation = now.Month > month ? "last" : "this";
            return FromMonthRelation(relation, month, now, isUpperLimit);
        }
    }
}