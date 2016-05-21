namespace Aims.Areas.ModAmrefOffice.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;
    using ModLocation.Models;

    public class AmrefOffice : IEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("amrefOfficeId")]
        public Guid Id { get; set; }

        [Display(Name = "Name of Amref Office")]
        [Required(ErrorMessage = "Name of AMREF office is a mandatory field")]
        public String amrefOfficeName { get; set; }

        [Display(Name = "AMREF office type")]
        [Required(ErrorMessage = "The AMREF office type is a mandatory field")]
        public Guid amrefOfficeTypeId { get; set; }

        [Display(Name ="Head of Office")]
        [Required(ErrorMessage ="Head of office is a mandatory field")]
        public Guid personId { get; set; }

        [Display(Name = "Country")]
        [Required(ErrorMessage = "Country")]
        public Guid countryId { get; set; }

        //[Display(Name = "Two-letter Country Code(ISO 3166-2 approved)")]
        //public Guid countryCode { get; set; }

        [Display(Name = "Office Status(Check if active)")]
        public bool amrefOfficeStatus { get; set; }

        public virtual Country Country { get; set; }
        public virtual Person People { get; set; }
        public virtual AmrefOfficeType AmrefOfficeType { get; set; }
    }
}