using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Web.Areas.ModBusinessPlan.ViewModels;

namespace Aims.Areas.ModBusinessPlan.ViewModels
{
    public class BusinessPlanDetail
    {
        private AimsDataContext db = new AimsDataContext();

        public BusinessPlan businessPlan { get; set; }
        public IEnumerable<BusinessPlanObjective> objectiveList { get; set; }
        public IEnumerable<BusinessPlanStrategicDirection> strategicDirectionList { get; set; }
        public IEnumerable<BusinessPlanHealthSystemBlock> healthSystemBlockList { get; set; }
        public IEnumerable<BusinessPlanFocusArea> focusAreaList { get; set; }
        public IEnumerable<BusinessPlanFocusArea> focusAreaSD { get; set; }
        public IEnumerable<BusinessPlanStrategicDirection> businessPlanStrategicDirections { get; set; }

        public IEnumerable<BpStrategicDirectionViewModel> BpsdViewModel { get; set; }

        public IEnumerable<StrategicDirectionObjective> strategicDirectionObjective { get; set;}

        public BusinessPlan getBusinessPlanById(Guid businessPlanId)
        {
            businessPlan = db.BusinessPlans.Find(businessPlanId);
            return businessPlan;
        }
        public IEnumerable<BusinessPlanObjective> getBusinessPlanObjectiveById(Guid businessPlanId)
        {
            // active=
            objectiveList = (from bpo in db.BusinessPlanObjectives where bpo.businessPlanId.Equals(businessPlanId) select bpo).ToList();
            return objectiveList;
        }
        public IEnumerable<BusinessPlanStrategicDirection> getBusinessStrategicDirectionById(Guid businessPlanId)
        {
            strategicDirectionList = (from bsd in db.BusinessPlanStrategicDirections where bsd.businessPlanId.Equals(businessPlanId) select bsd).ToList();
            return strategicDirectionList;
        }
        public IEnumerable<BusinessPlanFocusArea> getBusinessFocusAreaById(Guid businessPlanId)
        {
            focusAreaList = (from bfa in db.BusinessPlanFocusAreas where bfa.businessPlanId.Equals(businessPlanId) select bfa).ToList();
            return focusAreaList;
        }
        public IEnumerable<BusinessPlanHealthSystemBlock> getBusinessPlanHealthSystemBlockById(Guid businessPlanId)
        {
            healthSystemBlockList = (from bhs in db.BusinessPlanHealthSystemBlocks where bhs.businessPlanId.Equals(businessPlanId) select bhs).ToList();
            return healthSystemBlockList;
        }

        public IEnumerable<BusinessPlanFocusArea> getFocusAreaBySD(Guid businessPlanId)
        {
            var sdList = db.BusinessPlanStrategicDirections.Where(bs => bs.businessPlanId == businessPlanId).ToList();
            var faList = db.BusinessPlanFocusAreas.Where(fa => fa.businessPlanId == businessPlanId).ToList();
           // IEnumerable<BusinessPlanHealthSystemBlock>

           // List<BusinessPlanFocusArea> bhs = new List<BusinessPlanFocusArea>();
            

            foreach (var item in sdList)
            {
                //focusAreaSD = faList.Where(s => s.FocusAreas.StrategicDirectionObjetives.BusinessPlanStrategicDirections.strategicDirectionId == item.strategicDirectionId).ToList();
               // focusAreaSD = bhs;
            }
            return focusAreaSD;

        }

        public List<StrategicDirectionObjective> getStrategicDirectionObjectives(Guid businessPlanStrategicDirectionId)
        {

            List<StrategicDirectionObjective> sDObjective = new List<StrategicDirectionObjective>();

           sDObjective = db.StrategicDirectionObjectives.Where(s => s.businessPlanStrategicDirectionId == businessPlanStrategicDirectionId).ToList();
            // sDObjective=db.strategicDirectionObjective

            return sDObjective;
        }

        public IEnumerable<BpStrategicDirectionViewModel> getBpStrategicDirectionViewModel(IEnumerable<BusinessPlanStrategicDirection> bpsd)
        {
            List<BpStrategicDirectionViewModel> BpsdVModel = new List<BpStrategicDirectionViewModel>();

            foreach (var item in bpsd)
            {
                BpStrategicDirectionViewModel pp = new BpStrategicDirectionViewModel();
                pp.bpsd = db.BusinessPlanStrategicDirections.Find(item.Id);
                pp.sdo = db.StrategicDirectionObjectives.Where(s => s.businessPlanStrategicDirectionId == item.Id).ToList();
                if (pp != null)
                {
                    BpsdVModel.Add(pp);
                }
            }
            BpsdViewModel = BpsdVModel.AsEnumerable();
            return BpsdViewModel;
        }

    }
}