using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;


namespace Aims.Areas.ModTraining.Models
{
    public class Sponsor
    {
        [Key]
        public Guid sponsorId { get; set; }

        [Display(Name = "Sponsor Name")]
        [Required(ErrorMessage = "Sponsor Name is a mandatory field")]
        public String sponsorName { get; set; }

        [Display(Name="Contact person")]
        [Required(ErrorMessage="Contact person is a mandatory field")]
        public String contactPerson { get; set; }

    }
}