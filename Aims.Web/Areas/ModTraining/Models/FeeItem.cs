using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModTraining.Models
{
    public class FeeItem
    {
        [Key]
        public Guid courseFeeId { get; set; }

        [Display(Name = "Item Name")]
        [Required(ErrorMessage = "Item Name is a mandatory field")]
        public String itemName { get; set; }
        
        [Display(Name = "Course Unit")]
        [Required(ErrorMessage = "Course Unit is a mandatory field")]
        public Guid courseUnitId { get; set; }

        [Display(Name = "Amount")]
        [Required(ErrorMessage = "Amount is a mandatory field")]
        public float amount { get; set; }


        [Display(Name = "AMREF Apportionment")]
        [Required(ErrorMessage = "AMREF Apportionment is a mandatory field")]
        public float amrefApportionment { get; set; }

        public virtual CourseUnit CourseUnits { get; set; }
    }
}