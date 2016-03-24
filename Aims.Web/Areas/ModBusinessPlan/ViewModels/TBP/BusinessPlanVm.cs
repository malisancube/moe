using Aims.Areas.ModBusinessPlan.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModBusinessPlan.ViewModels.TBP
{
    public class BusinessPlanVm
    {
        public BusinessPlan businessPlan { get; set; }

        public int rmbaspan;

        public int rsobjectiveSpan;

        public int rResultSpan;

        public BusinessPlanStrategicDirection newmBa = new BusinessPlanStrategicDirection();

        public StrategicDirectionObjective newStrategicObjective = new StrategicDirectionObjective();

        public FocusArea newKeyResult = new FocusArea();

        public KeyInterventionArea newInterventionArea = new KeyInterventionArea();
        public List<BusinessPlanStrategicDirection> mainBusinessAreas { get; set; }

        public List<StrategicDirectionObjective> strategicObjectives { get; set; }

        public List<FocusArea> keyResult { get; set; }

        public List<KeyInterventionArea> keyInterventionAreas { get; set; }

        public AimsDataContext db = new AimsDataContext();

        public List<BusinessPlanStrategicDirection> getMainBusinessAreas(Guid businessPlanId)
        {
            mainBusinessAreas = new List<BusinessPlanStrategicDirection>();

            mainBusinessAreas = db.BusinessPlanStrategicDirections.Where(b => b.businessPlanId == businessPlanId).ToList();
            mainBusinessAreas.OrderBy(s => s.strategicDirectionCode);
            return mainBusinessAreas;
        }
        public List<BusinessPlanStrategicDirection> getMainBusinessAreasByOfficeId(Guid officeId, Guid businessPlanId)
        {
            mainBusinessAreas = new List<BusinessPlanStrategicDirection>();

            List<Guid> interventionId = new List<Guid>();

            interventionId = db.OfficeInterventionAreas.Where(o => o.amrefOfficeId == officeId).Select(i => i.keyInterventionAreaId).ToList();

            foreach (var item in interventionId)
            {
                KeyInterventionArea ki = new KeyInterventionArea();
                FocusArea ka = new FocusArea();
                StrategicDirectionObjective dso = new StrategicDirectionObjective();
                BusinessPlanStrategicDirection bpsd = new BusinessPlanStrategicDirection();
                ki = db.KeyInterventionAreas.Find(item);
                ka = db.FocusAreas.Find(ki.focusAreaId);
                dso = db.StrategicDirectionObjectives.Find(ka.StrategicDirectionObjectiveId);
                bpsd = db.BusinessPlanStrategicDirections.Find(dso.businessPlanStrategicDirectionId);
                if ((!mainBusinessAreas.Contains(bpsd))&&bpsd.businessPlanId==businessPlanId)
                {
                    mainBusinessAreas.Add(bpsd);
                }

                
            }
            mainBusinessAreas.OrderBy(b => b.strategicDirectionCode);
            return mainBusinessAreas;

        }

        public List<StrategicDirectionObjective> getStrategicObjectivesByOfficeId(Guid officeId, Guid strategicDirectionId,  Guid businessPlanId)
        {

            mainBusinessAreas = new List<BusinessPlanStrategicDirection>();

            List<Guid> interventionId = new List<Guid>();

            interventionId = db.OfficeInterventionAreas.Where(o => o.amrefOfficeId == officeId).Select(i => i.keyInterventionAreaId).ToList();

            foreach (var item in interventionId)
            {
                KeyInterventionArea ki = new KeyInterventionArea();
                FocusArea ka = new FocusArea();
                StrategicDirectionObjective dso = new StrategicDirectionObjective();
                BusinessPlanStrategicDirection bpsd = new BusinessPlanStrategicDirection();
                ki = db.KeyInterventionAreas.Find(item);
                ka = db.FocusAreas.Find(ki.focusAreaId);
                dso = db.StrategicDirectionObjectives.Find(ka.StrategicDirectionObjectiveId);
                bpsd = db.BusinessPlanStrategicDirections.Find(dso.businessPlanStrategicDirectionId);
                if ((!mainBusinessAreas.Contains(bpsd)) && bpsd.businessPlanId == businessPlanId)
                {
                    mainBusinessAreas.Add(bpsd);
                }


            }
            mainBusinessAreas.OrderBy(b => b.strategicDirectionCode);
            return mainBusinessAreas;
        }
        public List<BusinessPlanStrategicDirection> getMainBusinesAreaByProgramId(Guid officeProgramId, Guid businessPlanId)
        {
            mainBusinessAreas = new List<BusinessPlanStrategicDirection>();

            List<Guid> interventionId = new List<Guid>();

            interventionId =db.ProgramInterventionAreas.Where(p=>p.officeProgramId==officeProgramId).Select(p=>p.OfficeInterventionAreas.keyInterventionAreaId).ToList();

            foreach (var item in interventionId)
            {
                KeyInterventionArea ki = new KeyInterventionArea();
                FocusArea ka = new FocusArea();
                StrategicDirectionObjective dso = new StrategicDirectionObjective();
                BusinessPlanStrategicDirection bpsd = new BusinessPlanStrategicDirection();
                ki = db.KeyInterventionAreas.Find(item);
                ka = db.FocusAreas.Find(ki.focusAreaId);
                dso = db.StrategicDirectionObjectives.Find(ka.StrategicDirectionObjectiveId);
                bpsd = db.BusinessPlanStrategicDirections.Find(dso.businessPlanStrategicDirectionId);
                if ((!mainBusinessAreas.Contains(bpsd))&&bpsd.businessPlanId==businessPlanId)
                {
                    mainBusinessAreas.Add(bpsd);
                }


            }
            mainBusinessAreas.OrderByDescending(b => b.strategicDirectionCode);
            return mainBusinessAreas;

        }
        public List<StrategicDirectionObjective> getStrategicObjectives(Guid businessPlanStrategicDirectionId)
        {
            strategicObjectives = new List<StrategicDirectionObjective>();

            strategicObjectives = db.StrategicDirectionObjectives.Where(s => s.businessPlanStrategicDirectionId == businessPlanStrategicDirectionId).ToList();

            strategicObjectives.OrderByDescending(s => s.objectiveCode);
            return strategicObjectives;
        }
        public List<FocusArea> getKeyResults(Guid strategicDirectionObjectiveId)
        {
            keyResult = new List<FocusArea>();

            keyResult = db.FocusAreas.Where(f => f.StrategicDirectionObjectiveId == strategicDirectionObjectiveId).ToList();
            keyResult.OrderByDescending(r => r.focusAreaCode);
            return keyResult;
        }
        public List<KeyInterventionArea> getInternentionAreas(Guid focusAreaId)
        {
            keyInterventionAreas = new List<KeyInterventionArea>();

            keyInterventionAreas = db.KeyInterventionAreas.Where(a => a.focusAreaId == focusAreaId).ToList();
            keyInterventionAreas.OrderByDescending(k => k.keyInterventionCode);
            return keyInterventionAreas;
        }


        public BusinessPlanVm getBusinessPlan(Guid businessPlanId)
        {
            BusinessPlanVm bp = new BusinessPlanVm();

            bp.businessPlan = db.BusinessPlans.Find(businessPlanId);
            bp.mainBusinessAreas = bp.getMainBusinessAreas(businessPlanId);
            
            return bp;
        }

        public int getmbaspan(Guid businessPlanStrategicDirectionid)
        {
            BusinessPlanVm bp = new BusinessPlanVm();
           bp.strategicObjectives= bp.getStrategicObjectives(businessPlanStrategicDirectionid);

            foreach (var obj in bp.strategicObjectives)
            {
                bp.keyResult = new List<FocusArea>();
                bp.keyResult = bp.getKeyResults(obj.strategicDirectionObjectiveId);

                foreach (var result in bp.keyResult)
                {
                    bp.keyInterventionAreas = new List<KeyInterventionArea>();
                    bp.keyInterventionAreas = bp.getInternentionAreas(result.focusAreaId);
                }
            }

            if (bp.keyInterventionAreas==null)
            {
                bp.rmbaspan = 1;
            }
            else
            { 
            bp.rmbaspan = bp.keyInterventionAreas.Count();
            }
            return bp.rmbaspan;
        }

        public int getsobjectiveSpan(Guid strategicDirectionObjectiveId)
        {
            BusinessPlanVm bp = new BusinessPlanVm();
            bp.keyResult = bp.getKeyResults(strategicDirectionObjectiveId);

                            foreach (var result in bp.keyResult)
                {
                    bp.keyInterventionAreas = new List<KeyInterventionArea>();
                    bp.keyInterventionAreas = bp.getInternentionAreas(result.focusAreaId);
                }

            if (bp.keyInterventionAreas==null)
            {
                bp.rsobjectiveSpan = 1;
            }
            else
            { 
            bp.rsobjectiveSpan = bp.keyInterventionAreas.Count();
            }
            return bp.rsobjectiveSpan;
        }

        public int getKeyResultSpan(Guid keyResultId)
        {
            BusinessPlanVm bp = new BusinessPlanVm();
            bp.keyInterventionAreas = bp.getInternentionAreas(keyResultId);

         

            if (bp.keyInterventionAreas ==null)
            {
                bp.rsobjectiveSpan = 1;
            }
            else
            {
                bp.rsobjectiveSpan = bp.keyInterventionAreas.Count();
            }
            return bp.rsobjectiveSpan;
        }
    }
}