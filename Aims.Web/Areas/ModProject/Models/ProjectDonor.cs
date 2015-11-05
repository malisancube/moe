
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModDonor.Models;
using System.ComponentModel.DataAnnotations;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;


namespace Aims.Areas.ModProject.Models
{
    public class ProjectDonor
    {
        private AimsDataContext db = new AimsDataContext();
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid projectDonorId { get; set; }

        [Display(Name="Project")]
        [Required(ErrorMessage="The project name is a mandatory field")]
        public Guid projectId { get; set; }

        [Display(Name="Donor")]
        [Required(ErrorMessage="The Donor is a mandatory field")]
       
        public Guid donorId { get; set; }

        public virtual Donor Donors{ get; set; }

        public virtual Project Project { get; set; }
    }
}