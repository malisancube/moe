using Aims.Areas.ModAmrefOffice.Models;
using Aims.Models;
using Aims.Web.Areas.ModIndicator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
    public class OfficeCSA
    {
        private AimsDataContext db = new AimsDataContext();
        public AmrefOffice AmrefOffice { get; set; }

        public string countryCode { get; set; }

        public List<DepartmentIndicatorValue> departmentIndicatorValues { get; set; }
    }
}