namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class ManagingUnit
    {
        [Key]
        public Guid managingUnitId { get; set; }

        [Display(Name = "Managing Unit Name")]
        [Required(ErrorMessage = "Managing Unit Name is a mandatory field")]
        public String managingUnitName { get; set; }
    }
}