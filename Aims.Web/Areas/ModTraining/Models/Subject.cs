using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class Subject
    {
        [Key]
        public Guid subjectId { get; set; }

        [Display(Name="Subject Code")]
        [Required(ErrorMessage="Subject Code is a mandatory field")]
        public String subjectCode { get; set; }

        [Display(Name = "Subject Name")]
        [Required(ErrorMessage = "Subject Name is a mandatory field")]
        public String subjectName { get; set; }

    }
}