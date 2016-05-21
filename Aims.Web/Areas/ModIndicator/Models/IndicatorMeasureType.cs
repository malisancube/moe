using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Aims.Web.Areas.ModIndicator.Models
{
    public class IndicatorMeasureType
    {
        [Key]
        [Column("indicatorMeasureTypeId")]
        public Guid Id { get; set; }

        [Display(Name ="Measure Type")]
        public String measureType { get; set; }
    }
}
