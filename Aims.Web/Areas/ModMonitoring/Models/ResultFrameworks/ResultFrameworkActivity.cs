using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModMonitoring.Models
{
    public class ResultFrameworkActivity
    {
        public Guid resultFrameworkActivityId { get; set; }
        public Guid resultsFrameworkId { get; set; }
        public String activity { get; set; }
    }
}