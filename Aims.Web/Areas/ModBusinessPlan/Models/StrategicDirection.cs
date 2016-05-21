using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModProposal.Models;
using System.ComponentModel.DataAnnotations.Schema;
namespace Aims.Areas.ModBusinessPlan.Models
{
    public class StrategicDirection
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid strategicDirectionId { get; set; }

        [Display(Name="Main business Area")]
        [Required(ErrorMessage="Name of the strategic Direction is a Mandatory field")]
        public String strategicDirectionName { get; set; }

        [Display(Name="Main Business Area Code")]
        [Required(ErrorMessage="The strategic direction number is a mandatory field")]
        public String StrategicDirectionNumber { get; set; }

        [Display(Name="Status (check if Active)")]
        public bool strategicDirectionStatus { get; set; }


    }
}