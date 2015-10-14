
namespace Aims.Core.FormatParsers.PartParsers
{
    using System;
    using System.Text.RegularExpressions;

    [Priority(40)]
    public class MonthPartParser : MonthRelationPartParser
    {
        private static readonly Regex _parser = new Regex(string.Format(@"\G(?<month>{0})", Helper.GetMonthNames()), RegexOptions.IgnoreCase);

        public override Regex Regex
        {
            get
            {
                return _parser;
            }
        }

        public override DateTime? Parse(Match match, DateTime now, bool isUpperLimit)
        {
            int month = Helper.GetMonthNumber(match.Groups["month"].Value);
            string relation = now.Month > month ? "last" : "this";
            return this.FromMonthRelation(relation, month, now, isUpperLimit);
        }
    }
}