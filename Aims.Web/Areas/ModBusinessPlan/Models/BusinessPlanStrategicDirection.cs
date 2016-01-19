using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;


namespace Aims.Areas.ModBusinessPlan.Models
{
    
    public class BusinessPlanStrategicDirection:IEntity
    {
        private AimsDataContext db = new AimsDataContext();
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Key]
        [Column("businessPlanStrategicDirection")]
        public Guid Id { get; set; }

        [Display(Name = "Business Plan")]
        [Required(ErrorMessage = "The business plan is a mandatory field")]
        public Guid businessPlanId { get; set; }

        [Display(Name = "Strategic Direction Name")]
        public String StrategicDirectionName { get; set; }

        [Display(Name = "Strategic Direction")]
        public Guid strategicDirectionId { get; set; }


        [Display(Name ="Strategic Direction Code")]
        public String strategicDirectionCode { get; set; }
     
        public virtual BusinessPlan BusinessPlans { get; set; }
        public virtual StrategicDirection StrategicDirections { get; set; }

        public Guid setSDId()
        {

            strategicDirectionId = db.StrategicDirections.Where(s => s.strategicDirectionName == StrategicDirectionName).First().strategicDirectionId;
            return strategicDirectionId;

        }

    }
    }
