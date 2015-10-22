namespace Aims.Areas.ModMonitoring.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Activity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid activityId { get; set; }

        [Display(Name = "Output")]
        [Required(ErrorMessage = "Output is a required field")]
        public Guid resultFrameworkOutputd { get; set; }

        [Display(Name = "Activity")]
        [Required(ErrorMessage = "Activity is a mandatory field")]
        public String activity { get; set; }

        public virtual ResultFrameworkOutput ResultFrameworkOutputs { get; set; }
    }
}