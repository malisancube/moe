
namespace Aims.Core.FormatParsers.PartParsers
{
    using System;
    using System.Text.RegularExpressions;

    [Priority(80)]
    public class SingleTimeRelationPartParser : AmountTimeRelationPartParser
    {
        private static readonly Regex _parser = new Regex(string.Format(@"\G(?:a|an)\s+(?<time>{0})\s+(?<relation>ago|from now)", Helper.SingularTimeNames), RegexOptions.IgnoreCase);

        public override Regex Regex
        {
            get
            {
                return _parser;
            }
        }

        public override DateTime? Parse(Match match, DateTime now, bool isUpperLimit)
        {
            return this.FromRelationAmountTime(match.Groups["relation"].Value, 1, match.Groups["time"].Value, now, isUpperLimit);
        }
    }
}