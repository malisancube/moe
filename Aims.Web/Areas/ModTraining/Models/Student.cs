using Aims.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;
using System.Web.Mvc;

namespace Aims.Areas.ModTraining.Models
{
    public class Student
    {
       
        [Key]
        public Guid studentId { get; set; }

        [Display(Name = "Last Name")]
        [Required(ErrorMessage = "Last Name is a mandatory field")]
        public String lastName { get; set; }

        [Display(Name = "Other Names")]
        [Required(ErrorMessage = "Other Names is a mandatory field")]
        public String otherNames { get; set; }

        [Display(Name = "National ID/Passport")]
        [Required(ErrorMessage = "National ID/Passport is a mandatory field")]
        public String nationalId { get; set; }

        [Required(ErrorMessage = "Date of Birth is a mandatory field.")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Date of Birth")]
        public DateTime dateOfBirth { get; set; }

        [Display(Name="Gender")]
        public String gender { get; set; }
        //[Range(0, int.MaxValue)]
       /* public int X { get; set; }

        [Range(0, int.MaxValue)]
        public int Y { get; set; }

        [Range(1, int.MaxValue)]
        public int Width { get; set; }

        [Range(1, int.MaxValue)]
        public int Height { get; set; } */
      
        public string FullName
        {
            get
            {
                return lastName + ", " + otherNames;
            }
        }
       

    }
   
  
}