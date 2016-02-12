using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;
using Aims.Areas.ModIndicator.Models;
using Aims.Web.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModBusinessPlan.Models;

namespace Aims.Web.Areas.ModIndicator.Models
{
    public class DepartmentIndicatorValue:IEntity
    {
        [Key]
        [Column("departmentIndicatorValueId")]
        public Guid Id { get; set; }

        [Display(Name ="Department Theme Indicator")]
        [Required(ErrorMessage ="Department theme indicator is a mandatory field")]
        public Guid departmentThemeIndicatorId { get; set; }

        [Display(Name ="Financial Year")]
        [Required(ErrorMessage ="financial Year is a mandatory field")]
        public Guid financialYearId { get; set; }

        [Display(Name ="Month")]
        [Required(ErrorMessage ="Month is a mandatory field")]
        public String month { get; set; }

        
        [Display(Name ="Disaggregator")]
        [Required(ErrorMessage ="Disaggregator is a mandatory field")]
        public Guid disaggregatorId { get; set; }

        [Display(Name = "Indicator Value")]
        [Required(ErrorMessage = "Indicator Value is a mandatory field")]
        public String indicatorValue { get; set; }
        // public Offi AmrefOfficeDepartments { get; set; }

        [Display(Name ="Approve value")]
        public bool approved { get; set; }

        public DateTime datePosted { get; set; }

        public virtual DepartmentThemeIndicator Indicators { get; set; }

        public virtual FinancialYear FinancialYears { get; set; }

        public virtual OfficeDepartment OfficeDepartments { get; set; }

        public virtual List<Disaggregator> Disaggregators { get; set; }
    }
}