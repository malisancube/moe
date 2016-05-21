using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModReport.ViewModels;
using Aims.Models;
using Aims.Web.Areas.ModBusinessPlan.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModBusinessPlan.ViewModels
{
    public class BusinessPlanViewModel
    {
        private AimsDataContext db = new AimsDataContext();
        public BusinessPlan businessPlan { get; set; }

        public List<StrategicDirection> strategicDirections { get; set; }
        public List<BusinessPlanStrategicDirection> businessPlanStrategicDirections { get; set; }
        public List<StrategicDirectionObjective> strategicDirectionObjectives { get; set; }
        public List<BusinessPlanKeyResult> businessPlanKeyResults { get; set; }
        public List<BusinessPlanKeyIntervention> businessPlanKeyInterventions { get; set; }

        public RowspanValues rv { get; set; }


        public RowspanValues calculateRowspan(Guid businessPlanstrategicDirectionId)
        {
            rv = new RowspanValues();

            rv.keyInterventionRowspan = 1;
            rv.keyResultRowspan = db.BusinessPlanKeyResults.Where(k => k.StrategicDirectionObjectives.BusinessPlanStrategicDirections.Id == businessPlanstrategicDirectionId).Count();
            rv.sDObjectiveRowspan = db.BusinessPlanKeyResults.Where(r => r.StrategicDirectionObjectives.businessPlanStrategicDirectionId == businessPlanstrategicDirectionId).Count();
            rv.strategicDirectionRowspan = db.BusinessPlanKeyInterventions.Where(i => i.BusinessPlanKeyResults.StrategicDirectionObjectives.businessPlanStrategicDirectionId == businessPlanstrategicDirectionId).Count();

            return rv;
        }

        public List<StrategicDirection> getActiveStrategicDirections()
        {
            strategicDirections = new List<StrategicDirection>();

            strategicDirections = db.StrategicDirections.Where(s => s.strategicDirectionStatus == true).ToList();
            return strategicDirections;

        }

        public int keyResultRowspan(Guid businessplanKeyResultId)
        {
            int keyResultRowspan = db.BusinessPlanKeyInterventions.Where(i => i.businessPlanKeyResultId == businessplanKeyResultId).Count();
            return keyResultRowspan;
        }

        public void resetToCurrentBusinessPlan()
        {
            List<BusinessPlan> bp = new List<BusinessPlan>();
            bp = db.BusinessPlans.ToList();
            DateTime today = DateTime.Today;
            int daysFromStart;
            int daysFromEnd;
            List<BusinessPlan> presentBusinessPlans = new List<BusinessPlan>();

            foreach (var item in bp)
            {
                daysFromStart = (today - item.startDate).Days;
                daysFromEnd = (item.endDate - today).Days;

                if (daysFromStart > 0 && daysFromEnd > 0)
                {
                    item.closed = false;
                    db.Entry(item).State = EntityState.Modified;
                    db.SaveChanges();
                }
                else
                {
                    item.closed = true;
                }
            }

        }

        public List<BusinessPlanStrategicDirection> getBusinessPlanStrategicDirections(Guid businessPlanId)
        {
            List<BusinessPlanStrategicDirection>bps = new List<BusinessPlanStrategicDirection>();

            bps = db.BusinessPlanStrategicDirections.Where(b => b.businessPlanId == businessPlanId).ToList();

            return bps;
        }

        public List<StrategicDirectionObjective> getAllStrategicDirectionObjectives()
        {
            strategicDirectionObjectives = new List<StrategicDirectionObjective>();

            strategicDirectionObjectives = db.StrategicDirectionObjectives.ToList();

            return strategicDirectionObjectives;
        }

        public List<BusinessPlanKeyResult> getAllBusinessPlanKeyResults()
        {

            businessPlanKeyResults = new List<BusinessPlanKeyResult>();
            businessPlanKeyResults = db.BusinessPlanKeyResults.ToList();
            return businessPlanKeyResults;
        }

        public List<BusinessPlanKeyIntervention> getAllBusinessPlanKeyIntervention(Guid businessPlanid)
        {
            businessPlanKeyInterventions = new List<BusinessPlanKeyIntervention>();
            businessPlanKeyInterventions = db.BusinessPlanKeyInterventions.Where(k=>k.BusinessPlanKeyResults.StrategicDirectionObjectives.BusinessPlanStrategicDirections.businessPlanId==businessPlanid).ToList();

            return businessPlanKeyInterventions;
        }
        public List<StrategicDirectionObjective> getStrategicObjectives(Guid businessPlanStrategicDirectionId)
        {
            List<StrategicDirectionObjective> sdo = new List<StrategicDirectionObjective>();
           sdo= db.StrategicDirectionObjectives.Where(o=>o.businessPlanStrategicDirectionId==businessPlanStrategicDirectionId).ToList();

            return sdo;
        }

        public List<BusinessPlanKeyResult> getBusinessPlanKeyResults(Guid strategicDirectionObjectiveId)
        {
            List<BusinessPlanKeyResult> bpk = new List<BusinessPlanKeyResult>();

            bpk = db.BusinessPlanKeyResults.Where(k => k.strategicDirectionObjectiveId == strategicDirectionObjectiveId).ToList();

            return bpk;  
        }

        public List<BusinessPlanKeyIntervention> getBusinessPlanKeyIntervention(Guid businessPlanKeyResultId)
        {
            List<BusinessPlanKeyIntervention> bpi = new List<BusinessPlanKeyIntervention>();

            bpi = db.BusinessPlanKeyInterventions.Where(i => i.businessPlanKeyResultId == businessPlanKeyResultId).ToList();

            return bpi;


        }


        public BusinessPlanViewModel setBusinessPlan(Guid businessPlanId)
        {
            BusinessPlanViewModel bpv = new BusinessPlanViewModel();
            bpv.businessPlan = new BusinessPlan();
            bpv.businessPlanStrategicDirections = bpv.getBusinessPlanStrategicDirections(businessPlanId);
            bpv.strategicDirectionObjectives = bpv.getStrategicObjectives(businessPlanId);
            bpv.businessPlanKeyResults = bpv.getBusinessPlanKeyResults(businessPlanId);
            bpv.businessPlanKeyInterventions = bpv.getBusinessPlanKeyIntervention(businessPlanId);


            return bpv;

        }

        //rowspan calculators

        public List<BusinessPlanKeyIntervention> getBusinessPlanKeyInterventionByMBAId(Guid businessPlanStrategicDirectionId)
        {
            List<BusinessPlanKeyIntervention> ki = new List<BusinessPlanKeyIntervention>();
            ki = db.BusinessPlanKeyInterventions.Where(i => i.BusinessPlanKeyResults.StrategicDirectionObjectives.BusinessPlanStrategicDirections.Id== businessPlanStrategicDirectionId).ToList();
            return ki;
        }

        public List<BusinessPlanKeyIntervention> getBusinessPlanKeyInterventionByObjectiveId(Guid strategicDirectionObjectiveId)
        {
            List<BusinessPlanKeyIntervention> ki = new List<BusinessPlanKeyIntervention>();
            ki = db.BusinessPlanKeyInterventions.Where(i => i.BusinessPlanKeyResults.StrategicDirectionObjectives.businessPlanStrategicDirectionId == strategicDirectionObjectiveId).ToList();
            return ki;
        }

        public List<BusinessPlanKeyIntervention> getBusinessPlanKeyInterventionByResultAreaId(Guid businessPlanKeyResultId)
        {
            List<BusinessPlanKeyIntervention> ki = new List<BusinessPlanKeyIntervention>();
            ki = db.BusinessPlanKeyInterventions.Where(i => i.BusinessPlanKeyResults.businessPlanKeyResultId == businessPlanKeyResultId).ToList();
            return ki;
        }

        //end of rowspan calculators
    }
}