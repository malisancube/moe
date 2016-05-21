namespace Aims.Core.FormatParsers.PartParsers
{
    #region References

    using System;
    using System.Text.RegularExpressions;

    #endregion

    public interface IPartParser
    {
        Regex Regex { get; }

        DateTime? Parse(Match match, DateTime now, bool isUpperLimit);
    }
}