namespace Aims.Areas.ModRAWB.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class ActivityDescriptionCode
    {
        [Key]
        public Guid activityDescriptionCodeId { get; set; }

        [Display(Name = "Activity Description Code Type")]
        [Required(ErrorMessage = "Activity Description Code Type is a mandatory field")]
        public Guid activityDescriptionCodeTypeId { get; set; }

        [Display(Name = "Activity Description")]
        [Required(ErrorMessage = "Activity Description is a mandatory field")]
        public Guid activityDescriptionId { get; set; }

        [Display(Name = "Code Value")]
        [Required(ErrorMessage = "Code Value is a mandatory field")]
        public String codeValue { get; set; }

        public virtual ActivityDescriptionCodeType ActivityDescriptionCodeTypes { get; set; }
        public virtual ActivityDescription ActivityDescriptions { get; set; }
    }
}