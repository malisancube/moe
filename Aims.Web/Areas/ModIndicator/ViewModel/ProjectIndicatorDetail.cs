namespace Aims.Areas.ModIndicator.ViewModel
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Aims.Models;
    using ModBusinessPlan.Models;
    using Models;
    using ModProject.Models;

    public class ProjectIndicatorDetail
    {
        private readonly AimsDataContext db = new AimsDataContext();

        public Project project { get; set; }
        public List<Indicator> globalIndicators { get; set; }
        public List<HealthSystemBlockIndicator> HealthSystemBlockIndicators { get; set; }
        public List<StrategicDirectionIndicator> StrategicDirectionIndicators { get; set; }
        public List<ProjectIndicator> projectIndicators { get; set; }


        public List<HealthSystemBlockIndicator> getHealthSystemBlockIndicatorsByProjectId(Guid projectId)
        {
            var phsb = new List<ProjectHeathSystemBlock>();
            var hsb = new List<HealthSystemBlock>();
            HealthSystemBlockIndicators = new List<HealthSystemBlockIndicator>();
            phsb = (from phs in db.ProjectHeathSystemBlocks where phs.projectId.Equals(projectId) select phs).ToList();

            foreach (var item in phsb)
            {
                hsb.Add(item.HealthSystemBlock);
            }

            foreach (var item in hsb)
            {
                HealthSystemBlockIndicators.AddRange(
                    (from ihsb in db.HealthSystemBlockIndicators
                        where ihsb.healthSystemBlockId.Equals(item.healthSystemBlockId)
                        select ihsb).ToList());
            }

            return HealthSystemBlockIndicators;
        }


        public List<StrategicDirectionIndicator> getStrategicDirectionIndicatorsByProjectId(Guid projectId)

        {
            var psd = new List<ProjectStrategicDirection>();
            var sd = new List<StrategicDirection>();
            StrategicDirectionIndicators = new List<StrategicDirectionIndicator>();

            psd =
                (from psdirection in db.projectStrategicDirections
                    where psdirection.projectId.Equals(projectId)
                    select psdirection).ToList();

            foreach (var item in psd)
            {
                var sdd = db.StrategicDirections.Find(item.strategicDirectionId);
                sd.Add(sdd);
            }

            foreach (var item in sd)
            {
                // var sdId=item.strategicDirectionId.ToString();

                StrategicDirectionIndicators.AddRange(
                    (from isd in db.StrategicDirectionIndicators
                        where isd.strategicDirectionId.Equals(item.strategicDirectionId)
                        select isd).ToList());
            }


            return StrategicDirectionIndicators;
        }


        public List<Indicator> getGlobalIndicators()

        {
            globalIndicators = new List<Indicator>();

            globalIndicators = (from gi in db.Indicators where gi.globalUse select gi).ToList();

            return globalIndicators;
        }


        public List<ProjectIndicator> getProjectIndicatorsByProjectId(Guid projectId)
        {
            projectIndicators =
                (from pi in db.ProjectIndicators where pi.projectId.Equals(projectId) select pi).ToList();

            return projectIndicators;
        }
    }
}