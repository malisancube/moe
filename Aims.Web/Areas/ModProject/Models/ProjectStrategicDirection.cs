using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;
using System.ComponentModel.DataAnnotations.Schema;
namespace Aims.Areas.ModProject.Models
{
    public class ProjectStrategicDirection
    {
        private AimsDataContext db = new AimsDataContext();

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid projectStrategicDirectionId { get; set; }

        public Guid projectId { get; set; }

        [Display(Name = "Strategic Direction Name")]
        public Guid strategicDirectionId { get; set; }
       
        public virtual StrategicDirection StrategicDirections { get; set; }
        public virtual Project Project { get; set; }
    }
}