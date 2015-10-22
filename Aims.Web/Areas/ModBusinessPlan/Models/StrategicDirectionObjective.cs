namespace Aims.Areas.ModBusinessPlan.Models
{
    using System;

    public class StrategicDirectionObjective
    {
        public Guid strategicDirectionObjectiveId { get; set; }

        public Guid businessPlanStrategicDirectionId { get; set; }

        public String strategicDirectionObjective { get; set; }

        public virtual BusinessPlanStrategicDirection BusinessPlanStrategicDirections { get; set; }
    }
}