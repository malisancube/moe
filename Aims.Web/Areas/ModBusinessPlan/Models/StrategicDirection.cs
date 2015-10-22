using System;
using System.Collections.Generic;
using System.Linq;
using Syusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;el.DataAnnotations.Schema;
namespace Aims.Areas.ModBusinessPlan.Models
{
    public class StrategicDirection
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid strategicDirectionId { get; set; }

        [Display(Name="Name of Strategic Direction")]
        [Required(ErrorMessage="Name of the strategic Direction is a Mandatory field")]
        public String strategicDirectionName { get; set; }

        [Display(Name="Strategic Direction priority")]
        [Required(ErrorMessage="The strategic direction number is a mandatory field")]
        public String StrategicDirectionNumber { get; set; }

        [Display(Name="Status of the strategic Direction(check if Active)")]
        public bool strategicDirectionStatus { get; set; }


    }
}