using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModIndicator.Models
{
    public class ThematicIndicator
    {
        public Guid thematicIndicatorId { get; set; }

        [Display(Name = "Theme")]
        [Required(ErrorMessage = "Theme is a required field")]
        public Guid themeId { get; set; }

        [Display(Name = "Indicator")]
        [Required(ErrorMessage = "Indicator is a required field")]
        public Guid indicatorId { get; set; } 


        public virtual Theme Themes { get; set; }
        public virtual Indicator Indicators { get; set; }



    }
}