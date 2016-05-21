using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModIndicator.Models;
using System.ComponentModel.DataAnnotations.Schema;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModMonitoring.ViewModel;
using Aims.Models;

namespace Aims.Web.Areas.ModMonitoring.Models
{
    public class ProjectIndicatorValue : IEntity
    {
        [Key]
        [Column("projectIndicatorValueId")]
        public Guid Id { get; set; }

        [Display(Name ="Project Title")]
        [Required(ErrorMessage ="Project Title is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name ="Financial Year")]
        [Required(ErrorMessage ="Financial Year is a mandatory field")]
        public Guid fincancialYearId { get; set; }

        public string FinancialYearName { get; set; }

        [Display(Name ="Date Reported")]
        [Required(ErrorMessage ="Date reported is a mandatory field")]
        public DateTime dateReported { get; set; }

        [Display(Name ="Indicator")]
        [Required(ErrorMessage ="Indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        [Display(Name ="First Disaggregator")]

        public Guid? disaggregator1 { get; set; }

        [Display(Name ="Second Disaggregator")]
        public Guid? disaggregator2 { get; set; }

        [Display(Name ="Month")]
        [Required(ErrorMessage ="Month is a mandatory field")]
        public String month { get; set; }

        [Display(Name = "Value")]
        public string ActualValue { get; set; }

        public bool confirmed { get; set; }
        public bool approved { get; set; }

        public virtual Project Projects { get; set; }

        public virtual Indicator Indicators { get; set; }

        public virtual List<DisaggregatorSet> Disaggregators { get; set; }

        public string comments { get; internal set; }
        public string DisaggregatorValue { get; internal set; }
    }
}