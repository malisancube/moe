using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class Unit
    {
        [Key]
        public Guid unitId { get; set; }

        [Display(Name="Unit Name")]
        [Required(ErrorMessage="Unit Name is mandatory field")]
        public String unitName { get; set; }
    }
}