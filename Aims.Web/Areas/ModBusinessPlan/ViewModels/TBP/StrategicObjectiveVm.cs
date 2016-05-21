using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModBusinessPlan.ViewModels.TBP
{
    public class StrategicObjectiveVm
    {
        private AimsDataContext db = new AimsDataContext();

        public StrategicDirectionObjective strategicDirectionObjectives = new StrategicDirectionObjective();

        public List<KeyResultVm> keyResults = new List<KeyResultVm>();
    }
}