using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class StudentCourseInvoice
    {
        [Key]
        public Guid invoiceId { get; set; }

        [Display(Name = "Invoice Number")]
        [Required(ErrorMessage = "Invoice Number is a mandatory field")]

        public String invoiceNo { get; set; }

        [Display(Name = "Admission No")]
        [Required(ErrorMessage = "Admission No is a mandatory field")]
        public String admissionNo { get; set; }

        [Display(Name = "Course Unit Registration")]
        [Required(ErrorMessage = "Course Unit Registration is a mandatory field")]
        public Guid courseUnitRegistrationId { get; set; }

        [Display(Name = "Amount")]
        [Required(ErrorMessage = "Amount is a mandatory field")]
        public float amount { get; set; }

        [Display(Name = "Discount")]
        [Required(ErrorMessage = "Discount is a mandatory field")]
        public float discount { get; set; }

        public virtual CourseUnitRegistration CourseUnitRegistrations { get; set; }
    }
}