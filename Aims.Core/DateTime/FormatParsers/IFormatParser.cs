
using Aims.Core.DateTimeExtensions;

namespace Aims.Core.FormatParsers
{
    using System;

    public interface IFormatParser
    {
        DateTimeRange Parse(string content, DateTime now);
    }
}