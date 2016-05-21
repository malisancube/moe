using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModIndicator.Models;

namespace Aims.Web.Areas.ModIndicator.Models
{
   public  class IndicatorSubIndicator
    {
        [Key]
        [Column("indicatorSubIndicatorId")]
        public Guid Id { get; set; }

        [Display(Name ="Primary Indicator")]
        [Required(ErrorMessage ="Primary Indicator is a mandatory field")]
        public Guid primaryIndicatorId { get; set; }

        [Display(Name ="Sub-Indicator")]
        [Required(ErrorMessage ="Secondary Indicator is a mandatory field")]
        public Guid subIndicatorId { get; set; }

        public virtual Indicator PrimaryIndicator { get; set; }
        public virtual Indicator SubIndicator { get; set; }
    }
}
