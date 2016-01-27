using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;
using Aims.Areas.ModIndicator.Models;
using Aims.Web.Areas.ModAmrefOffice.Models;

namespace Aims.Web.Areas.ModIndicator.Models
{
    public class DepartmentIndicatorValue:IEntity
    {
        [Key]
        [Column("departmentIndicatorValueId")]
        public Guid Id { get; set; }

        [Display(Name= "Department")]
        [Required(ErrorMessage ="Department is a mandatory field")]
        public Guid officeDepartmentId { get; set; }

        [Display(Name ="Indicator")]
        [Required(ErrorMessage ="Indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        [Display(Name ="Disaggregator")]
        [Required(ErrorMessage ="Disaggregator is a mandatory field")]
        public Guid disaggregatorId { get; set; }

        [Display(Name ="Indicator Value")]
        [Required(ErrorMessage ="Indicator Value is a mandatory field")]
        public String indicatorValue { get; set; }

       // public Offi AmrefOfficeDepartments { get; set; }

        public virtual Indicator Indicators { get; set; }

        public virtual OfficeDepartment OfficeDepartments { get; set; }

        public virtual List<Disaggregator> Disaggregators { get; set; }
    }
}