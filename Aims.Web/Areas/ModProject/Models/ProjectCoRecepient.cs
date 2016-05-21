using Aims.Areas.ModProject.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModProject.Models
{
    public class ProjectCoRecepient
    {

        [Key]
        [Column("projectCoRecepientId")]
        public Guid projectCoRecepientId { get; set; }

        [Display(Name ="Name of Recepient Type")]
        [Required(ErrorMessage ="Name of Recepient Type is a mandatory field")]
        public String projectCoRecepientName { get; set; }

        [Display(Name ="Recepient Type")]
        [Required(ErrorMessage ="Recepient Type is a mandatory field")]
        public Guid projectRecepientTypeId { get; set; }

        [Display(Name ="Amount Received")]
        [Required(ErrorMessage ="Amount Received is a mandatory field")]
        public Double AmountReceived { get; set; }

        [Display(Name ="Currency")]
        [Required(ErrorMessage ="Currency is a mandatory field")]
        public String Currency { get; set; }

        [Display(Name = "Project title")]
        [Required(ErrorMessage = "Project Title is a mandatory field")]
        public Guid ProjectId { get; set; }

        public virtual Project Project { get; set; }
        public virtual ProjectRecepientType ProjectRecepientTypes { get; set; }
    }
}