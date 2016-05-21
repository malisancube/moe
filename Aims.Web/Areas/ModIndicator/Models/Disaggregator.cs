using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Aims.Models;

namespace Aims.Areas.ModIndicator.Models
{
    public class Disaggregator:IEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("disaggregatorId")]
        public Guid Id { get; set; }

        [Display(Name = "Disaggregator")]
        [Required(ErrorMessage = "Disaggregator Description is a mandatory field")]
        public String disaggregatorDescription { get; set; }

        public string ActualValue { get; set; }
    }
}