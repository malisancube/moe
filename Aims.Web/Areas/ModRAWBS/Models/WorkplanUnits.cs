using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModRAWB.Models
{
    public class WorkplanUnits
    {
        [Key]
        public Guid workplanunitsId { get; set; }
        public Guid workplanId { get; set; }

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

        public virtual Workplan Workplans { get; set; }
    }
}