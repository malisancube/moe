
using Aims.Core.DateTimeExtensions;
using Aims.Core.FormatParsers.PartParsers;

namespace Aims.Core.FormatParsers
{
    using System;
    using System.Collections.Generic;
    using System.Text.RegularExpressions;

    using Core.FormatParsers.PartParsers;

    [Priority(25)]
    public class TwoPartFormatParser : IFormatParser
    {
        private static readonly Regex _beginRegex = new Regex(@"^\s*");

        private static readonly Regex _delimiterRegex = new Regex(@"\G(?:\s*-\s*|\s+TO\s+)", RegexOptions.IgnoreCase);

        private static readonly Regex _endRegex = new Regex(@"\G\s*$");

        public TwoPartFormatParser()
        {
            this.Parsers = new List<IPartParser>(DateTimeRange.PartParsers);
        }

        public TwoPartFormatParser(IEnumerable<IPartParser> parsers, bool includeDefaults = false)
        {
            this.Parsers = new List<IPartParser>(parsers);
            if (includeDefaults)
            {
                this.Parsers.AddRange(DateTimeRange.PartParsers);
            }
        }

        public List<IPartParser> Parsers { get; private set; }

        public DateTimeRange Parse(string content, DateTime now)
        {
            int index = 0;
            Match begin = _beginRegex.Match(content, index);
            if (!begin.Success)
            {
                return null;
            }

            index += begin.Length;

            DateTime? start = null;
            foreach (IPartParser parser in this.Parsers)
            {
                Match match = parser.Regex.Match(content, index);
                if (!match.Success)
                {
                    continue;
                }

                start = parser.Parse(match, now, false);
                if (start == null)
                {
                    continue;
                }

                index += match.Length;
                break;
            }

            Match delimiter = _delimiterRegex.Match(content, index);
            if (!delimiter.Success)
            {
                return null;
            }

            index += delimiter.Length;

            DateTime? end = null;
            foreach (IPartParser parser in this.Parsers)
            {
                Match match = parser.Regex.Match(content, index);
                if (!match.Success)
                {
                    continue;
                }

                end = parser.Parse(match, now, true);
                if (end == null)
                {
                    continue;
                }

                index += match.Length;
                break;
            }

            if (!_endRegex.IsMatch(content, index))
            {
                return null;
            }

            if (start == null)
            {
                start = DateTime.MinValue;
            }

            if (end == null)
            {
                end = DateTime.MaxValue;
            }

            return new DateTimeRange(start.Value, end.Value);
        }
    }
}