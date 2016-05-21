using Aims.Areas.ModIndicator.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModAmrefOffice.Models
{
    public class ThematicReport : IEntity
    {
        [Key]
        [Column("thematicReportId")]
        public Guid Id { get; set; }

        [Display(Name ="Department")]
        [Required(ErrorMessage ="Department is a mandatory field")]
        public Guid officeDepartmentId { get; set; }


        [Display(Name ="Disaggregator")]
        [Required(ErrorMessage ="Disaggregator is a mandatory field")]
        public Guid indicatorDisaggregatorId { get; set; }

        [Display(Name ="Value")]
        [Required(ErrorMessage ="The indicator value is a mandatory field")]
        public String disaggregatorValue { get; set; }

        //this will be picked as a timestamp at the time of entering the record.
        [Display(Name ="Date reported")]
        public DateTime dateReported { get; set; }

        [Display(Name ="Entered by:")]
        //should automatically pick the name of the person whose account is logged in when updating this record
        public Guid personId { get; set; }


        public virtual OfficeDepartment OfficeDepartments { get; set; }
        public virtual IndicatorDisaggregator IndicatorDisaggregators { get; set; }
        public virtual Person People { get; set; }

    }
}