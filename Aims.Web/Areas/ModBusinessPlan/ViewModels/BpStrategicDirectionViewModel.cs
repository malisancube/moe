using Aims.Areas.ModBusinessPlan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModBusinessPlan.ViewModels
{
    public class BpStrategicDirectionViewModel
    {
       public BusinessPlanStrategicDirection bpsd { get; set; }

       public List<StrategicDirectionObjective> sdo { get; set; }
    }
}