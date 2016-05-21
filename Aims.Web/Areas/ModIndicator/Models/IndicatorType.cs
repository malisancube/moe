using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModIndicator.Models
{
    public class IndicatorType
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid indicatorTypeId { get; set; }

        [Display(Name = "Indicator Type Name")]
        [Required(ErrorMessage = "The name of the indicatory type is a mandatory field")]
        public String indicatorTypeName { get; set; }

        [Display(Name = "Indicator type Status(Check if active)")]
        public bool indicatorTypeStatus { get; set; }
    }
}