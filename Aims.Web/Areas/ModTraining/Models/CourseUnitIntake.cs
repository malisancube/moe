namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Aims.Models;

    public class CourseUnitIntake
    {
        private AimsDataContext db = new AimsDataContext();

        [Key]
        public Guid courseUnitIntakeId { get; set; }

        [Display(Name = "Course Unit")]
        public Guid unitId { get; set; }

        [Display(Name = "Course Intake")]
        public Guid courseIntakeId { get; set; }

        [Display(Name = "Name of unit Intake")]
        public String courseUnitIntakeName { get; set; }

        [Display(Name = "Commencement Date")]
        public DateTime startDate { get; set; }

        [Display(Name = "Completion Date")]
        public DateTime endDate { get; set; }

        public virtual CourseIntake CourseIntakes { get; set; }
        public virtual Unit Units { get; set; }
    }
}