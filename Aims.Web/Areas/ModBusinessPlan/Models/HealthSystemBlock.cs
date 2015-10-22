using System;
using System.Collections.Generic;
using System.Linq;
using Syusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;ace Aims.Areas.ModBusinessPlan.Models
{
    public class HealthSystemBlock
    {
        
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid healthSystemBlockId { get; set; }

        [Display(Name="Health System Block Name")]
        [Required(ErrorMessage="The name of the health system block is a mandatory field")]
        public String healthSystemBlockName { get; set; }

        [Display(Name="Health System Block Status (Check if active)")]
        public bool healthSystemBlockStatus { get; set; }

        
    }
}