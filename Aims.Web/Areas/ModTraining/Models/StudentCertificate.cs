using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class StudentCertificate
    {
        [Key]
        public Guid studentCertficateId { get; set; }

        [Display(Name="Course Name")]
        [Required(ErrorMessage="Course Name is mandatory field")]
        public Guid studentId { get; set; }

        [Display(Name = "Certificate Serial")]
        [Required(ErrorMessage = "Certificate Serial No is mandatory field")]
        public String admissionNo { get; set; }

        [Display(Name = "Certificate Serial")]
        [Required(ErrorMessage = "Certificate Serial No is mandatory field")]
        public String certificateSerial { get; set; }

        [Display(Name = "Date Issued")]
        [Required(ErrorMessage = "Date Issued is mandatory field")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime dateIssued { get; set; }

        [Display(Name = "Certificate Collected")]
        public bool collected { get; set; }

        [Display(Name = "Date Collected")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime dateCollected { get; set; }

        public virtual Student Students { get; set; }

        
    }
}