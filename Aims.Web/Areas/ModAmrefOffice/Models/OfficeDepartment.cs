using Aims.Areas.ModAmrefOffice.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModAmrefOffice.Models
{
    public class OfficeDepartment
    {
        [Key]
        [Column("officeDepartmentId")]
        public Guid id { get; set; }

        [Display(Name ="Department")]
        [Required(ErrorMessage ="Name of the department is a mandatory field")]
        public Guid departmentId { get; set; }


        [Display(Name="Amref Office")]
        [Required(ErrorMessage ="Amref Office is a mandatory field")]
        public Guid amrefOfficeId { get; set; }


        public virtual Department Departments { get; set; }
        public virtual AmrefOffice AmrefOffices { get; set; }
    }
}