using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Aims.Areas.ModBusinessPlan.Models;

namespace Aims.Areas.ModProject.Models
{
    public class ProjectAnnualBudget
    {
        [Key]
        public Guid projectAnnualBudgetId { get; set; }

        [Display(Name="Project Title")]
        [Required(ErrorMessage = "Project Title is required")]
        public Guid projectId { get; set; }

        [Display(Name = "Financial Year")]
        [Required(ErrorMessage = "Year is a mandatory field")]
        public Guid fincancialYearId { get; set; }

        [Display(Name = "Currency Type")]
       
        public String currencyType { get; set; }

        [Display(Name = "Amount(USD)")]
        [Required(ErrorMessage = "Amount(USD) is a mandatory field")]
        public float amount { get; set; }

        public virtual Project Projects { get; set; }

        public virtual FinancialYear FinancialYears { get; set; }
    }
}