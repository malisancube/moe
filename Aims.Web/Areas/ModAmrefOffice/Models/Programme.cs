using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Web.Areas.ModAmrefOffice.Models
{
    public class Programme
    {
        [Key]
        public Guid programmeId { get; set; }

        [Display(Name ="Programme Name")]
        [Required(ErrorMessage ="Programme Name is a mandatory field")]
        public String programme { get; set; }

        [Display(Name ="Is the programme Active?")]
        public bool active { get; set; }
    }
}