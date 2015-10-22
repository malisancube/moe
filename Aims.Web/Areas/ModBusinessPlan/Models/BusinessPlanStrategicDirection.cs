namespace Aims.Areas.ModBusinessPlan.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using Aims.Models;

    public class BusinessPlanStrategicDirection
    {
        private readonly AimsDataContext db = new AimsDataContext();

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Key]
        public Guid businessPlanStrategicDirectionId { get; set; }

        [Display(Name = "Business Plan")]
        [Required(ErrorMessage = "The business plan is a mandatory field")]
        public Guid businessPlanId { get; set; }

        [Display(Name = "Strategic Direction Name")]
        public String StrategicDirectionName { get; set; }

        [Display(Name = "Strategic Direction")]
        public Guid strategicDirectionId { get; set; }

        public Guid setSDId()
        {
            strategicDirectionId =
                db.StrategicDirections.Where(s => s.strategicDirectionName == StrategicDirectionName)
                    .First()
                    .strategicDirectionId;
            return strategicDirectionId;
        }

        public IEnumerable<BusinessPlanFocusArea> falist
        {
            get
            {
                var fa =
                    db.BusinessPlanFocusAreas.Where(
                        f =>
                            f.FocusAreas.StrategicDirectionObjetives.BusinessPlanStrategicDirections
                                .strategicDirectionId == strategicDirectionId);
                return fa;
            }
        }

        public virtual BusinessPlan BusinessPlans { get; set; }
        public virtual StrategicDirection StrategicDirections { get; set; }
    }
}