using System;
using System.Collections.Generic;
using System.Linq;
usiusing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;pace Aims.Areas.ModProject.Models
{
    public class ProjectRecepientType
    {   
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid projectRecepientTypeId { get; set; }

        [Display(Name="Recepient type Name")]
        [Required(ErrorMessage="Recepient type name is a mandatory field")]
        public String recepientTypeName { get; set; }

        [Display(Name="Status")]
        public bool projectRecepientTypeStatus { get; set; }
    }
}