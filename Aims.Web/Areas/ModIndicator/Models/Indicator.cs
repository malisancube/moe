using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Aims.Models;

namespace Aims.Areas.ModIndicator.Models
{
    public class Indicator:IEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Key]
        [Column("indicatorId")]
        public Guid Id { get; set; }

        [Display(Name = "Indicator name")]
        [Required(ErrorMessage = "The indicator name is a mandatory field")]
        public String indicatorName { get; set; }

        [Display(Name = "Indicator Description")]
        [Required(ErrorMessage = "The indicator description is a mandatory field")]
        public String indicatorDescription { get; set; }

        [Display(Name = "Indicator Status")]
        [Required(ErrorMessage = "The indicator Status is a required field")]
        public Guid indicatorStatusId { get; set; }

        [Display(Name = "Is this indicator for use across all projects?")]
        public bool globalUse { get; set; }

        public virtual IndicatorStatus IndicatorStatuses { get; set; }

    }
}