using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModBusinessPlan.ViewModels.TBP
{
    public class MainBusinessAreaVm
    {
        private AimsDataContext db = new AimsDataContext();
         
        public StrategicDirection mainBusinessArea = new StrategicDirection();

        public List<StrategicObjectiveVm> strategicObjective = new List<StrategicObjectiveVm>();

    }
}