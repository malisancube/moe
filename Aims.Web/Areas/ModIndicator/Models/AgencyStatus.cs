using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModIndicator.Models
{
    public class AgencyStatus
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid agencyStatusId { get; set; }

        [Display(Name = "Name of Agency Status")]
        [Required(ErrorMessage = "The name of the agency status is a mandatory field")]
        public String agencyStatusName { get; set; }
    }
}