using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModIndicator.Models;
using Aims.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModBusinessPlan.Models;

namespace Aims.Areas.ModIndicator.ViewModel
{
    public class ProjectIndicatorDetail
    {
        private AimsDataContext db = new AimsDataContext();

        public Project project { get; set; }
        public List<Indicator> globalIndicators { get; set; }
        public List<HealthSystemBlockIndicator> HealthSystemBlockIndicators { get; set; }
        public List<StrategicDirectionIndicator> StrategicDirectionIndicators { get; set; }
        public List<ProjectIndicator> projectIndicators { get; set; }


        public List<HealthSystemBlockIndicator> getHealthSystemBlockIndicatorsByProjectId(Guid projectId)
        {
            List<ProjectHeathSystemBlock> phsb = new List<ProjectHeathSystemBlock>();
            List<HealthSystemBlock> hsb=new List<HealthSystemBlock>();
            HealthSystemBlockIndicators = new List<HealthSystemBlockIndicator>();
            phsb = (from phs in db.ProjectHeathSystemBlocks where phs.projectId.Equals(projectId) select phs).ToList();

            foreach (var item in phsb)
            {
                hsb.Add(item.HealthSystemBlock); 
            }

            foreach (var item in hsb)
            {
                HealthSystemBlockIndicators.AddRange((from ihsb in db.HealthSystemBlockIndicators where ihsb.healthSystemBlockId.Equals(item.healthSystemBlockId) select ihsb).ToList());
            }

            return HealthSystemBlockIndicators;
        }


        public List<StrategicDirectionIndicator> getStrategicDirectionIndicatorsByProjectId(Guid projectId) 
        
        {
            List<ProjectStrategicDirection> psd = new List<ProjectStrategicDirection>();
            List<StrategicDirection> sd = new List<StrategicDirection>();
            StrategicDirectionIndicators = new List<StrategicDirectionIndicator>();

            psd = (from psdirection in db.projectStrategicDirections where psdirection.projectId.Equals(projectId) select psdirection).ToList();

            foreach (var item in psd)
            {
                var sdd=db.StrategicDirections.Find(item.strategicDirectionId);
                sd.Add(sdd);
            }

            foreach (var item in sd)
            {
               // var sdId=item.strategicDirectionId.ToString();

                StrategicDirectionIndicators.AddRange((from isd in db.StrategicDirectionIndicators where isd.strategicDirectionId.Equals(item.strategicDirectionId) select isd).ToList());
            }


            return StrategicDirectionIndicators;
        }


        public List<Indicator> getGlobalIndicators() 
        
        {
            globalIndicators = new List<Indicator>();

            globalIndicators = (from gi in db.Indicators where gi.globalUse == true select gi).ToList();

            return globalIndicators;
        
        }


        public List<ProjectIndicator> getProjectIndicatorsByProjectId(Guid projectId) 
        {
            projectIndicators = (from pi in db.ProjectIndicators where pi.projectId.Equals(projectId) select pi).ToList();

            return projectIndicators;
        }


       
    }
}
