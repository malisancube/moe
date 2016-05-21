using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Models;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModTraining.Models
{
    public class Tutor    {
        [Key]
        public Guid tutorId { get; set; }

        [Display(Name="Last Name")]
        [Required(ErrorMessage="Last Name")]
        public String lastName { get; set; }

        [Display(Name = "Other Names")]
        [Required(ErrorMessage = "Other Names")]
        public String otherNames { get; set; }

        public string FullName
        {
            get
            {
                return lastName + ", " + otherNames;
            }
        }
       
    }
}