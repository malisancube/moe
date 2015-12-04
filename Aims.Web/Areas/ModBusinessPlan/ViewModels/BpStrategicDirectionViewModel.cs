using Aims.Areas.ModBusinessPlan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModBusinessPlan.ViewModels
{
    public class BpStrategicDirectionViewModel
    {
        BusinessPlanStrategicDirection bpsd { get; set; }

        List<StrategicDirectionObjective> sdo { get; set; }
    }
}