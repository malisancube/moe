using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aims.Areas.ModLocation.Models
{
    using Aims.Models;

    public class Country : IEntity
    {
        [Key]
        [Column("countryId")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        [Display(Name="Country Name")]
        [Required(ErrorMessage="The country name is a mandatory field")]
        public String countryName { get; set; }

        [Display(Name ="Two Digit ISO Country Code")]
        [Required(ErrorMessage ="The two digit Country Code is a mandatory field")]
        public String countryCode { get; set; }


        [Display(Name = "Country Status")]
        [Required(ErrorMessage = "Country Status is a mandatory field")]
        public Guid countryStatusId { get; set; }

        [Display(Name="Country Active(Check if active)")]
        public bool countryActive { get; set; }

        public virtual CountryStatus CountryStatuses { get; set; }
    }
}