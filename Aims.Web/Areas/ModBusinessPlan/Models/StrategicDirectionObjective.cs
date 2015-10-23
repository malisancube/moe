using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModBusinessPlan.Models
{
    public class StrategicDirectionObjective
    {
        public Guid strategicDirectionObjectiveId { get; set; }

        public Guid businessPlanStrategicDirectionId { get; set; }

        public String strategicDirectionObjective { get; set; }

        public virtual BusinessPlanStrategicDirection BusinessPlanStrategicDirections { get; set; }

    }
}