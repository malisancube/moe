namespace Aims.Areas.ModMonitoring.Models
{
    using System;

    public class ResultFrameworkActivity
    {
        public Guid resultFrameworkActivityId { get; set; }
        public Guid resultsFrameworkId { get; set; }
        public String activity { get; set; }
    }
}