using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Aims.Models;

namespace Aims.Areas.ModBusinessPlan.Models
{
    public class FinancialYear:IEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Key]
        [Column("fincancialYearId")]
        public Guid Id { get; set; }

        [Display(Name="Name of financial year")]
        [Required(ErrorMessage="The name of the financial year is a mandatory field")]
        public String financialYearName { get; set; }

        [Display(Name="Start Date")]
        [Required(ErrorMessage="The start Date is a mandatory field")]
        [DisplayFormat(DataFormatString = "{0:d}", ApplyFormatInEditMode = true)]
        public DateTime startDate { get; set; }

        [Display(Name="End date")]
        [DisplayFormat(DataFormatString = "{0:d}", ApplyFormatInEditMode = true)]
        [Required(ErrorMessage="The end date is a mandatory field")]
        public DateTime endDate { get; set; }

        [Display(Name="Financial year status(Check if still active)")]
        public bool financialYearStatus { get; set; }
    }

}