namespace Aims.Web.Areas.ModAmrefOffice.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Areas.ModIndicator.Models;
    using Aims.Models;

    public class DepartmentThemeIndicator : IEntity
    {
        [Key]
        [Column("departmentThemeIndicatorId")]
        public Guid Id { get; set; }

        [Display(Name = "Department")]
        [Required(ErrorMessage = "Name of the department is a mandatory field")]
        public Guid officeDepartmentId { get; set; }

        [Display(Name = "Theme")]
        public Guid themeId { get; set; }


        [Display(Name = "Indicator")]
        [Required(ErrorMessage = ("Indicator is a mandatory field"))]
        public Guid indicatorId { get; set; }

        [ForeignKey("officeDepartmentId")]
        public virtual OfficeDepartment OfficeDepartments { get; set; }

        [ForeignKey("themeId")]
        public virtual Theme Themes { get; set; }

        [ForeignKey("indicatorId")]
        public virtual Indicator Indicators { get; set; }
    }
}