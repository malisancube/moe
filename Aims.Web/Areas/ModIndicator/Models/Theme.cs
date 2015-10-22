namespace Aims.Areas.ModIndicator.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using ModAmrefOffice.Models;

    public class Theme
    {
        public Guid themeId { get; set; }

        [Display(Name = "Amref Office")]
        [Required(ErrorMessage = "Amref Office is a required field")]
        public Guid amrefOfficeId { get; set; }

        [Display(Name = "Theme")]
        [Required(ErrorMessage = "Theme is a required field")]
        public String themeName { get; set; }

        public virtual AmrefOffice AmrefOffices { get; set; }
    }
}