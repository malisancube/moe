using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModBusinessPlan.Models;

namespace Aims.Web.Areas.ModBusinessPlan.Models
{
   public  class ProjectInterventionArea
    {
        public Guid projectInterventionAreaId { get; set; }

        public Guid projectId { get; set; }

        public Guid keyInterventionAreaId { get; set; }

        public virtual Project Projects { get; set; }

        public virtual KeyInterventionArea KeyInterventionAreas { get; set; }
    }
}
