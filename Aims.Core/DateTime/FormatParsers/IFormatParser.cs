namespace Aims.Core.FormatParsers
{
    #region References

    using System;
    using DateTimeExtensions;

    #endregion

    public interface IFormatParser
    {
        DateTimeRange Parse(string content, DateTime now);
    }
}