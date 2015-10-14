
using Aims.Core.DateTimeExtensions;

namespace Aims.Core.FormatParsers
{
    using System;
    using System.Text.RegularExpressions;

    [Priority(70)]
    public class SingleTimeRelationFormatParser : RelationAmountTimeFormatParser
    {
        private static readonly Regex _parser = new Regex(string.Format(@"^\s*(?<relation>{0})\s+(?<time>{1})\s*$", Helper.RelationNames, Helper.SingularTimeNames), RegexOptions.IgnoreCase);

        public override DateTimeRange Parse(string content, DateTime now)
        {
            Match m = _parser.Match(content);
            if (!m.Success)
            {
                return null;
            }

            return this.FromRelationAmountTime(m.Groups["relation"].Value, 1, m.Groups["time"].Value, now);
        }
    }
}