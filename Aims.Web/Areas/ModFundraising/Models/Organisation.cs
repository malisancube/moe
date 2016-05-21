using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModFundraising.Models
{
    public class Organisation
    {
        [Key]
        public Guid organisationId { get; set; }
        [Display(Name="Name of organisation")]
        [Required(ErrorMessage="Name of organisation is a mandatory field")]
        public String organisationName { get; set; }

        [Display(Name="Is the organisation Active/Still in contact with AMREF?")]
        public bool organisationActive { get; set; }
    }
}