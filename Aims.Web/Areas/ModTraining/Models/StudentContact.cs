using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class StudentContact
    {
        [Key]
        public Guid studentContactId { get; set; }

        [Display(Name="Student Name")]
        [Required(ErrorMessage="Student Name is a mandatory field")]
        public Guid studentId { get; set; }

        [Display(Name = "Student Contact Type")]
        [Required(ErrorMessage = "Student Contact Type is a mandatory field")]
        public Guid contactTypeId { get; set; }

        [Display(Name = "Student Contact Value")]
        [Required(ErrorMessage = "Student Contact Value is a mandatory field")]
        public String studentContactValue { get; set; }

        public virtual Student Students { get; set; }
        public virtual ContactType ContactTypes { get; set; }

    }
}