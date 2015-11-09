using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModLocation.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModAmrefOffice.Models
{
    public class AmrefOffice
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid amrefOfficeId { get; set; }

        [Display(Name = "Name of Amref Office")]
        [Required(ErrorMessage = "Name of AMREF office is a mandatory field")]
        public String amrefOfficeName { get; set; }

        [Display(Name = "AMREF office type")]
        [Required(ErrorMessage = "The AMREF office type is a mandatory field")]
        public Guid amrefOfficeTypeId { get; set; }

        [Display(Name = "Country")]
        [Required(ErrorMessage = "Country")]
        public Guid countryId { get; set; }

        [Display(Name = "Two-letter Country Code(ISO 3166-2 approved)")]
        public Guid countryCode {get;set;}

        [Display(Name="Office Status(Check if active)")]
        public bool amrefOfficeStatus { get; set; }

        public virtual Country Country { get; set; }
        public virtual AmrefOfficeType AmrefOfficeType { get; set; }
    }
}