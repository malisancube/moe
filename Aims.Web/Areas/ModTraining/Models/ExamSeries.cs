using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class ExamSeries
    {
        [Key]
        public Guid examSeriesId { get; set; }

        [Display(Name = "Course Exam")]
        [Required(ErrorMessage = "Course Exam is a mandatory field")]
        public Guid examId { get; set; }

        [Display(Name = "Series Name")]
        [Required(ErrorMessage = "Series Name is a mandatory field")]
        public String seriesName { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-mm-yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Start Date")]
        [Required(ErrorMessage = "Start Date is a mandatory field")]
        public DateTime startDate { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-mm-yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "End Date")]
        [Required(ErrorMessage = "End Date is a mandatory field")]
        public DateTime endDate { get; set; }

        public  virtual Exam Exams { get; set; }
    }
       
}