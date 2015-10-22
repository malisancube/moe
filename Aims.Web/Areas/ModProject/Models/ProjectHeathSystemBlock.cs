using System;
using System.Collections.Generic;
using System.Linq;
usiusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;
    using ModBusinessPlan.Models;namespace Aims.Areas.ModProject.Models
{
    public class ProjectHeathSystemBlock
    {
        private AimsDataContext db =new AimsDataContext();
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid projectHealthSystemBlockId { get; set; }
        public Guid projectId { get; set; }

        [Display(Name = "Health System Block")]
        [Required(ErrorMessage = "Health system block is a mandatory field")]
        public Guid healthSystemBlockId { get; set; }
       
        public virtual Project Project { get; set; }
        public virtual HealthSystemBlock HealthSystemBlock { get; set; }
    }
}