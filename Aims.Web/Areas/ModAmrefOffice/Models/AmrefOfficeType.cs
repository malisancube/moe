using System;
using System.Collections.Generic;
using System.Linq;
using Susing System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;ce Aims.Areas.ModAmrefOffice.Models
{
    public class AmrefOfficeType
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid amrefOfficeTypeId { get; set; }

        [Display(Name="Name of office Type")]
        [Required(ErrorMessage="Name of office type is a mandatory field")]
        public String AmrefOfficeTypeName { get; set; }

        [Display(Name="Status of office type(Check if active)")]
        public bool officeTypeStatus { get; set; }
    }
}