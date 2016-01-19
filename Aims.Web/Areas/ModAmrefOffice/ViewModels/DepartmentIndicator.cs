using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Web.Areas.ModAmrefOffice.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
    public class DepartmentIndicator
    {
        public Indicator indicator { get; set; }
        public List<Theme> theme { get; set; }

        public Department department { get; set; }

        public AmrefOffice amrefOffice { get; set; }

        public List<FinancialYear> financialYear { get; set; }
    }
}