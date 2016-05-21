using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace Aims.Web.Areas.ModIndicator.Models
{
  public  class TbpIndicatorSubIndicator
    {
        [Key]
        [Column("tbpIsubIndicatorId")]
        public Guid Id { get; set; }

        public Guid businessPlanId { get; set; }

        [Display(Name ="Primary Indicator")]
        [Required(ErrorMessage ="Primary indicator is a mandatory field")]
        public Guid primaryIndicatorId { get; set; }

        [Display(Name ="Sub-Indicator")]
        [Required(ErrorMessage ="Sub-Indicator is a mandatory field")]
        public Guid subIndicatorId { get; set; }
    }   
}
