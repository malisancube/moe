
namespace Aims.Core.FormatParsers.PartParsers
{
    using System;
    using System.Text.RegularExpressions;

    public interface IPartParser
    {
        Regex Regex { get; }

        DateTime? Parse(Match match, DateTime now, bool isUpperLimit);
    }
}