using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModProject.Models
{
    public class ProjectPartner
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid projectPartnerId { get; set; }
        public Guid projectId { get; set; }

        [Display(Name="Partner's Name")]
        [Required(ErrorMessage="Partner's name is a required field")]
        public String partnerName { get; set; }

        public virtual Project Projects { get; set; }
    }
}