namespace Aims.Areas.ModAmrefOffice.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class AmrefOfficeType : IEntity
    {
        [Key]
        [Column("amrefOfficeTypeId")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        [Display(Name = "Name of office Type")]
        [Required(ErrorMessage = "Name of office type is a mandatory field")]
        public String AmrefOfficeTypeName { get; set; }

        [Display(Name = "Status of office type(Check if active)")]
        public bool officeTypeStatus { get; set; }
    }
}