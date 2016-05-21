using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace Aims.Areas.ModTraining.Models
{
    public class ManagingUnit
    {
        [Key]
        public Guid managingUnitId { get; set; }

        [Display(Name = "Managing Unit Name")]
        [Required(ErrorMessage = "Managing Unit Name is a mandatory field")]
        public String managingUnitName { get; set; }
    }
}