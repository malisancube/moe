namespace Aims.Areas.ModAmrefOffice.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Aims.Models;

    public class OfficeProgram : IEntity
    {
        [Key]
        public Guid Id { get; set; }

        [Display(Name = "Amref Office")]
        [Required(ErrorMessage = "Amref Office is a mandatory Field")]
        public Guid amrefOfficeId { get; set; }


        [Display(Name = "Programme Name")]
        [Required(ErrorMessage = "Programe name is a mandatory field")]
        public String officeProgramName { get; set; }

        [Display(Name = "Is the program Active?")]
        public bool status { get; set; }

        public virtual AmrefOffice AmrefOffices { get; set; }
    }
}