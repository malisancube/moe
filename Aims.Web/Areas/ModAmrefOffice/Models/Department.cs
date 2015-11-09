using Aims.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModAmrefOffice.Models
{
    public class Department
    {
        [Key]
        [Column("departmentId")]
        public Guid id { get; set; }

        [Display(Name="Name of department")]
        [Required(ErrorMessage ="Name of the department is a mandatory field")]
        public String  departmentName { get; set; }

       
    }
}