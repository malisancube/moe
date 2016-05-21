using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class Exam
    {
        [Key]
        public Guid examId { get; set; }

        [Display(Name = "Exam Name")]
        [Required(ErrorMessage = "Exam Name is a mandatory field")]
        public String examName { get; set; }
    }
}