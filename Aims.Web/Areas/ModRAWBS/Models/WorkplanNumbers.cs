using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModRAWB.Models
{
    public class WorkplanNumbers
    {
        [Key]
        public Guid workplanNmbersId { get; set; }
        public Guid workplanId { get; set; }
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

        public virtual Workplan Workplans { get; set; }
    }
}