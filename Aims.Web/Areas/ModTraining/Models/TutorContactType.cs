using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class TutorContactType
    {
        [Key]
        public Guid tutorContactTypeId { get; set; }
        [Display(Name="Contact Type Name")]
        [Required(ErrorMessage="Contact Type Name is required")]
        public String contactTypeName { get; set; }
    }
}