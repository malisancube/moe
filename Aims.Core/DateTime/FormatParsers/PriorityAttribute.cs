namespace Aims.Core.FormatParsers
{
    #region References

    using System;

    #endregion

    public class PriorityAttribute : Attribute
    {
        public PriorityAttribute(int priority)
        {
            Priority = priority;
        }

        public int Priority { get; private set; }
    }
}