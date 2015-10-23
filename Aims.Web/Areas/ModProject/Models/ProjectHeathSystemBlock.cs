using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModProject.Models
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