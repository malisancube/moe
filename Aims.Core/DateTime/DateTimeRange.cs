
using Aims.Core.FormatParsers;
using Aims.Core.FormatParsers.PartParsers;

namespace Aims.Core.DateTimeExtensions
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    using Core.FormatParsers;
    using Core.FormatParsers.PartParsers;

    public class DateTimeRange : IEquatable<DateTimeRange>, IComparable<DateTimeRange>
    {
        public static DateTimeRange Empty = new DateTimeRange(DateTime.MinValue, DateTime.MaxValue);

        public const string DefaultSeparator = " - ";

        private readonly DateTime _start;

        private readonly DateTime _end;

        public DateTimeRange(DateTime start, DateTime end)
        {
            this._start = start < end ? start : end;
            this._end = end > start ? end : start;
        }

        public DateTime Start
        {
            get
            {
                return this._start;
            }
        }

        public DateTime End
        {
            get
            {
                return this._end;
            }
        }

        public DateTime UtcStart
        {
            get
            {
                return this.Start != DateTime.MinValue ? this.Start.ToUniversalTime() : this.Start;
            }
        }

        public DateTime UtcEnd
        {
            get
            {
                return this.End != DateTime.MaxValue ? this.End.ToUniversalTime() : this.End;
            }
        }

        public static bool operator ==(DateTimeRange left, DateTimeRange right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            if (((object)left == null) || ((object)right == null))
            {
                return false;
            }

            return (left.Start == right.Start) && (left.End == right.End);
        }

        public static bool operator !=(DateTimeRange left, DateTimeRange right)
        {
            return !(left == right);
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            var other = obj as DateTimeRange;
            if ((object)other == null)
            {
                return false;
            }

            return (this.Start == other.Start) && (this.End == other.End);
        }

        public bool Equals(DateTimeRange other)
        {
            if ((object)other == null)
            {
                return false;
            }

            return (this.Start == other.Start) && (this.End == other.End);
        }

        public override int GetHashCode()
        {
            return (this.Start.Ticks + this.End.Ticks).GetHashCode();
        }

        public override string ToString()
        {
            return this.ToString(DefaultSeparator);
        }

        public string ToString(string separator)
        {
            return this.Start + separator + this.End;
        }

        public int CompareTo(DateTimeRange other)
        {
            if (other == null)
            {
                return 1;
            }

            if (this.Equals(other))
            {
                return 0;
            }

            return this.Start.CompareTo(other.End);
        }

        public DateTimeRange Add(TimeSpan timeSpan)
        {
            return new DateTimeRange(this.Start.SafeAdd(timeSpan), this.End.SafeAdd(timeSpan));
        }

        public DateTimeRange Subtract(TimeSpan timeSpan)
        {
            return new DateTimeRange(this.Start.SafeSubtract(timeSpan), this.End.SafeSubtract(timeSpan));
        }

        public bool Intersects(DateTimeRange other)
        {
            return this.Contains(other.Start) || this.Contains(other.End);
        }

        public DateTimeRange Intersection(DateTimeRange other)
        {
            DateTime greatestStart = this.Start > other.Start ? this.Start : other.Start;
            DateTime smallestEnd = this.End < other.End ? this.End : other.End;

            if (greatestStart > smallestEnd)
            {
                return null;
            }

            return new DateTimeRange(greatestStart, smallestEnd);
        }

        public bool Contains(DateTime time)
        {
            return time >= this.Start && time <= this.End;
        }

        private static List<IFormatParser> _formatParsers = null;

        public static List<IFormatParser> FormatParsers
        {
            get
            {
                if (_formatParsers == null)
                {
                    IList<Type> formatParserTypes = TypeHelper.GetDerivedTypes<IFormatParser>().SortByPriority();
                    _formatParsers = new List<IFormatParser>(formatParserTypes.Select(t => Activator.CreateInstance(t) as IFormatParser));
                }

                return _formatParsers;
            }
        }

        private static List<IPartParser> _partParsers = null;

        public static List<IPartParser> PartParsers
        {
            get
            {
                if (_partParsers == null)
                {
                    IList<Type> partParserTypes = TypeHelper.GetDerivedTypes<IPartParser>().SortByPriority();
                    _partParsers = new List<IPartParser>(partParserTypes.Select(t => Activator.CreateInstance(t) as IPartParser));
                }

                return _partParsers;
            }
        }

        public static DateTimeRange Parse(string content)
        {
            return Parse(content, DateTime.Now);
        }

        public static DateTimeRange Parse(string content, DateTime now)
        {
            if (string.IsNullOrEmpty(content))
            {
                return Empty;
            }

            foreach (IFormatParser parser in FormatParsers)
            {
                DateTimeRange range = parser.Parse(content, now);
                if (range != null)
                {
                    return range;
                }
            }

            return Empty;
        }

        public static IEnumerable<Tuple<string, int>> MonthsBetween(
           DateTime startDate,
           DateTime endDate)
        {
            DateTime iterator;
            DateTime limit;

            if (endDate > startDate)
            {
                iterator = new DateTime(startDate.Year, startDate.Month, 1);
                limit = endDate;
            }
            else
            {
                iterator = new DateTime(endDate.Year, endDate.Month, 1);
                limit = startDate;
            }

            var dateTimeFormat = CultureInfo.CurrentCulture.DateTimeFormat;
            while (iterator <= limit)
            {
                yield return Tuple.Create(
                    dateTimeFormat.GetMonthName(iterator.Month),
                    iterator.Year);
                iterator = iterator.AddMonths(1);
            }
        }
    }
}