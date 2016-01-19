using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModIndicator.Models;

namespace Aims.Web.Areas.ModMonitoring.Models
{
    public class ProjectIndicatorValue
    {
        [Key]
        public Guid projectIndicatorValueId { get; set; }

        [Display(Name ="Project Title")]
        [Required(ErrorMessage ="Project Title is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name ="Financial Year")]
        [Required(ErrorMessage ="Financial Year is a mandatory field")]
        public Guid fincancialYearId { get; set; }

        [Display(Name ="Date Reported")]
        [Required(ErrorMessage ="Date reported is a mandatory field")]
        public DateTime dateReported { get; set; }

        [Display(Name ="Indicator")]
        [Required(ErrorMessage ="Indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        [Display(Name ="First Disaggregator")]

        public Guid disaggregator1 { get; set; }

        [Display(Name ="Second Disaggregator")]
        public Guid disaggregator2 { get; set; }

        [Display(Name ="October")]
        public int? oct { get; set; }

        [Display(Name = "November")]
        public int? nov { get; set; }

        [Display(Name = "December")]
        public int? dec { get; set; }

        [Display(Name = "January")]
        public int? jan { get; set; }

        [Display(Name = "February")]
        public int? feb { get; set; }

        [Display(Name = "March")]
        public int? mar { get; set; }

        [Display(Name = "April")]
        public int? apr { get; set; }

        [Display(Name = "May")]
        public int? may { get; set; }

        [Display(Name = "June")]
        public int? jun { get; set; }

        [Display(Name = "July")]
        public int? jul { get; set; }

        [Display(Name = "August")]
        public int? aug { get; set; }

        [Display(Name = "September")]
        public int? sept { get; set; }

        public bool confirmed { get; set; }
        public bool approved { get; set; }

        public virtual Project Projects { get; set; }

        public virtual Indicator Indicators { get; set; }

        public Disaggregator Disaggregators { get; set; }


    }
}