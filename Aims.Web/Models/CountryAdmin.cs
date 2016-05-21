using Aims.Areas.ModAmrefOffice.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Models
{
    public class CountryAdmin
    {
        public Guid countryAdminId { get; set; }

        [Display(Name = "User Name")]
        [Required(ErrorMessage = "User Name is a mandatory field")]
        public Guid personId { get; set; }

        [Display(Name = "Project Name")]
        [Required(ErrorMessage = "Project Name is a mandatory field")]
        public Guid amrefOfficeId { get; set; }

        public bool approved { get; set; }

        public virtual AmrefOffice AmrefOffices { get; set; }
        public virtual Person Persons { get; set; }
    }
}