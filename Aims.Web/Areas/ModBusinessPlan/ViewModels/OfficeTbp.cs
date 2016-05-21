using Aims.Areas.ModAmrefOffice.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModBusinessPlan.ViewModels
{
    public class OfficeTbp
    {
        public AmrefOffice office { get; set; }

        public BpStrategicDirectionViewModel mainBusinessArea { get; set; }

    }
}