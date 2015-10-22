namespace Aims.Areas.ModTraining.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class Unit
    {
        [Key]
        public Guid unitId { get; set; }

        [Display(Name = "Unit Name")]
        [Required(ErrorMessage = "Unit Name is mandatory field")]
        public String unitName { get; set; }
    }
}