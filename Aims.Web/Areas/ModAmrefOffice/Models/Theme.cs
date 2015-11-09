using Aims.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModAmrefOffice.Models
{
    public class Theme
    {
       

        [Column("themeId")]
        public Guid id { get; set; }

        [Display(Name="Theme")]
        [Required(ErrorMessage ="Name of the theme is a mandatory field")]
        public String themeName { get; set; }

    }
}