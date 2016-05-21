using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Aims.Web.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModIndicator.Models;

namespace Aims.Web.Areas.ModIndicator.Models
{
    class ServiceUnitIndicator
    {
        [Key]
        [Column("serviceUnitIndicatorId")]
        public Guid Id { get; set; }

        [Display(Name ="Service Unit")]
        [Required(ErrorMessage ="Service Unit is a mandatory field")]
        public Guid officeDepartmentId { get; set; }

        [Display(Name ="Indicator")]
        [Required(ErrorMessage ="Indicator is a mandatory field")]
        public Guid indicatorId { get; set; }

        public virtual OfficeDepartment OfficeDepartments { get; set; }

        public virtual Indicator Indicators { get; set; }
    }
}
