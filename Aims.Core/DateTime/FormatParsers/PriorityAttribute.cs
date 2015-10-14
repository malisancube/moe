
namespace Aims.Core.FormatParsers
{
    using System;

    public class PriorityAttribute : Attribute
    {
        public PriorityAttribute(int priority)
        {
            this.Priority = priority;
        }

        public int Priority { get; private set; }
    }
}