using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModDonor.Models;
using Aims.Areas.ModProject.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Models
{
    public class GlobalSearch
    {
        private AimsDataContext db = new AimsDataContext();

        public List<AmrefOffice> projectImplementingOffices { get; set; }

        public List<AmrefOffice> projectSupportOffices { get; set; }

        public List<StrategicDirection> MainBusinessAreas { get; set; }

        public List<Person> projectLeads { get; set; }

        public List<Donor> Donors { get; set; }

        public List<FinancialYear> financialYears { get; set; }

        public float minValue { get; set; }

        public float maxvalue { get; set; }
    }
}