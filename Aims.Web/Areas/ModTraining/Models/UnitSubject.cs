using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class UnitSubject
    {
        [Key]
        public Guid unitSubjectId { get; set; }

        [Display(Name="Course Unit")]
        [Required(ErrorMessage="Course Unit is a mandatory field")]
        public Guid unitId { get; set; }

        [Display(Name = "Subject")]
        [Required(ErrorMessage = "Subject is a mandatory field")]
        public Guid subjectId { get; set; }

        public virtual Unit Units { get; set; }
        public virtual Subject Subjects { get; set; }
    }
}