using Aims.Areas.ModIndicator.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModAmrefOffice.Models
{
    public class DepartmentThemeIndicator
    {
        [Key]
        [Column("departmentThemeIndicatorId")]
        public Guid id { get; set; }

        [Display(Name="Department")]
        [Required(ErrorMessage ="Name of the department is a mandatory field")]
        public Guid officeDepartmentId { get; set; }

        [Display(Name ="Theme")]
        [Required(ErrorMessage ="Theme is a mandatory field")]
        public Guid themeId { get; set; }


        [Display(Name ="Indicator")]
        [Required(ErrorMessage =("Indicator is a mandatory field"))]
        public Guid indicatorId { get; set; }

        public virtual OfficeDepartment OfficeDepartments { get; set; }
        public virtual Theme Themes { get; set; }

        public virtual Indicator Indicators { get; set; }
    }
}