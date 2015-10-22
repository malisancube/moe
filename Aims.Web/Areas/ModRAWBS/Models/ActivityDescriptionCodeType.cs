namespace Aims.Areas.ModRAWB.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class ActivityDescriptionCodeType
    {
        [Key]
        public Guid activityDescriptionCodeTypeId { get; set; }

        [Display(Name = "Activity Description Code Type Name")]
        [Required(ErrorMessage = "Activity Description Code Type Name is a mandatory field")]
        public String activityDescriptionCodeTypeName { get; set; }
    }
}