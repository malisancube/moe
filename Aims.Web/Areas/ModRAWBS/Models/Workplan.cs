using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;

namespace Aims.Areas.ModRAWB.Models
{
    public class Workplan
    {
        [Key]
        public Guid workplanId { get; set; }
        
        [Display(Name="Project")]
        [Required(ErrorMessage="Projects is a mandatory field")]
        public Guid projectId { get; set; }
        
        [Display(Name="Objective")]
        [Required(ErrorMessage="Objective is a mandatory field")]
        public Guid businessPlanObjectiveId { get; set; }
        
        [Display(Name="Activity")]
        [Required(ErrorMessage="Activity is a mandatory field")]
        public Guid activityDescriptionId { get; set; }

        [Display(Name="Output")]
        [Required(ErrorMessage="Output is a mandatory field")]
        public String activityOutput { get; set; }

       [Display(Name="Lead Person")]
        [Required(ErrorMessage="Lead person is a mandatory field")]
        public String persons { get; set; }

        [Display(Name="Account Description")]
        [Required(ErrorMessage="The Account Description is a mandatory field")]
        public Guid accountDescriptionId { get; set; }

        [Display(Name="Unit Cost")]
        [Required(ErrorMessage="Unit Cost is a mandatory field")]
        public float unitCost { get; set; }

        [Display(Name="Risk, Assumptions and any other comments")]
        [Required(ErrorMessage = "The Risk/Assumption is a mandatory field")]
        public String riskAssumptions { get; set; }

        [Display(Name = "Oct Number")]
        public int octNum { get; set; }
        [Display(Name = "Nov Number")]
        public int novNum { get; set; }
        [Display(Name = "Dec Number")]
        public int decNum { get; set; }
        [Display(Name = "Jan Number")]
        public int janNum { get; set; }
        [Display(Name = "Feb Number")]
        public int febNum { get; set; }
        [Display(Name = "Mar Number")]
        public int marNum { get; set; }
        [Display(Name = "Apr Number")]
        public int aprNum { get; set; }
        [Display(Name = "May Number")]
        public int mayNum { get; set; }
        [Display(Name = "Jun Number")]
        public int junNum { get; set; }
        [Display(Name = "Jul Number")]
        public int julNum { get; set; }
        [Display(Name = "Aug Number")]
        public int augNum { get; set; }
        [Display(Name = "Sep Number")]
        public int sepNum { get; set; }

        [Display(Name = "Oct Units")]
        public int OctUnit { get; set; }
        [Display(Name = "Nov Units")]
        public int novUnit { get; set; }
        [Display(Name = "Dec Units")]
        public int decUnit { get; set; }
        [Display(Name = "Jan Units")]
        public int janUnit { get; set; }
        [Display(Name = "Feb Units")]
        public int febUnit { get; set; }
        [Display(Name = "Mar Units")]
        public int marUnit { get; set; }
        [Display(Name = "Apr Units")]
        public int aprUnit { get; set; }
        [Display(Name = "May Units")]
        public int mayUnit { get; set; }
        [Display(Name = "Jun Units")]
        public int junUnit { get; set; }
        [Display(Name = "Jul Units")]
        public int julUnit { get; set; }
        [Display(Name = "Aug Units")]
        public int augUnit { get; set; }
        [Display(Name = "Sep Units")]
        public int sepUnit { get; set; }


        public virtual Project Projects  { get; set; }
        public virtual BusinessPlanObjective BusinessPlanObjectives { get; set; }
        //public virtual Person Persons { get; set; }
        public virtual AccountDescription AccountDescriptions { get; set; }
        public virtual ActivityDescription ActivityDescriptions { get; set; }
        
    }
}