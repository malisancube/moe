using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModBusinessPlan.Models.OfficeBusinessPlan.ProgrammeBusinessPlan;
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


        public bool containsOfficeIntervention(Guid keyInterventionAreaId, Guid officeId)
        {
            bool response=false;
            OfficeInterventionArea oia = new OfficeInterventionArea();
            oia = db.OfficeInterventionAreas.Where(a => a.amrefOfficeId == officeId && a.keyInterventionAreaId == keyInterventionAreaId).FirstOrDefault();

            if (oia != null)
            {
                response = true;
            }

            return response;
        }

        public bool programContainsKeyIntervention(Guid keyInterventionAreaId, Guid officeProgramId)
        {

            bool response = false;
            ProgramInterventionArea pia = new ProgramInterventionArea();
            pia = db.ProgramInterventionAreas.Where(a => a.officeProgramId == officeProgramId && a.keyInterventionAreaId == keyInterventionAreaId).FirstOrDefault();

            if (pia != null)
            {
                response = true;
            }

            return response;
        }
        public bool containsOfficeProgramIntervention(Guid keyInterventionAreaId, Guid officeProgramId)
        {
            bool response = false;
            ProgramInterventionArea oia = new ProgramInterventionArea();
            oia = db.ProgramInterventionAreas.Where(a => a.officeProgramId == officeProgramId && a.keyInterventionAreaId == keyInterventionAreaId).FirstOrDefault();

            if (oia != null)
            {
                response = true;
            }

            return response;
        }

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

        public Guid getOfficeKeyInterventionAreaById(Guid KeyinterventionAreaId, Guid officeId)
        {
            OfficeInterventionArea oi = new OfficeInterventionArea();
            oi = db.OfficeInterventionAreas.Where(o => o.amrefOfficeId == officeId && o.keyInterventionAreaId == KeyinterventionAreaId).FirstOrDefault();
            
            return oi.officeInterventionAreaId;

        }

        public List<StrategicDirectionObjective> getStrategicObjectivesByOfficeId(Guid officeId, Guid BusinessPlanStrategicDirectionId)
        {
            strategicObjectives = new List<StrategicDirectionObjective>();
            List<StrategicDirectionObjective> newSdo = new List<StrategicDirectionObjective>();
            strategicObjectives = db.StrategicDirectionObjectives.Where(s => s.businessPlanStrategicDirectionId == BusinessPlanStrategicDirectionId).ToList();
            List<FocusArea> kresults = new List<FocusArea>();
            List<KeyInterventionArea> interventions = new List<KeyInterventionArea>();
            interventions = db.OfficeInterventionAreas.Where(o => o.amrefOfficeId == officeId).Select(i=>i.KeyInterventionAreas).ToList();

            foreach (var item in strategicObjectives)
            {
                List<FocusArea> fa = new List<FocusArea>();
                fa = db.FocusAreas.Where(f => f.StrategicDirectionObjectiveId == item.strategicDirectionObjectiveId).ToList();
                foreach (var ii in interventions)
                {
                    FocusArea ff = new FocusArea();
                    ff = fa.Where(i => i.focusAreaId == ii.focusAreaId).FirstOrDefault();

                    if (ff != null)
                    {
                        newSdo.Add(item);
                    }

                }
            }

            //mainBusinessAreas = new List<BusinessPlanStrategicDirection>();

            //List<Guid> interventionId = new List<Guid>();

            //interventionId = db.OfficeInterventionAreas.Where(o => o.amrefOfficeId == officeId).Select(i => i.keyInterventionAreaId).ToList();

            //foreach (var item in interventionId)
            //{
            //    KeyInterventionArea ki = new KeyInterventionArea();
            //    FocusArea ka = new FocusArea();
            //    StrategicDirectionObjective dso = new StrategicDirectionObjective();
            //    BusinessPlanStrategicDirection bpsd = new BusinessPlanStrategicDirection();
            //    ki = db.KeyInterventionAreas.Find(item);
            //    ka = db.FocusAreas.Find(ki.focusAreaId);
            //    dso = db.StrategicDirectionObjectives.Find(ka.StrategicDirectionObjectiveId);
            //    bpsd = db.BusinessPlanStrategicDirections.Find(dso.businessPlanStrategicDirectionId);
            //    if ((!mainBusinessAreas.Contains(bpsd)) && bpsd.businessPlanId == businessPlanId)
            //    {
            //        mainBusinessAreas.Add(bpsd);
            //    }


            //}
            //mainBusinessAreas.OrderBy(b => b.strategicDirectionCode);
            //return mainBusinessAreas;
            newSdo.OrderBy(d => d.objectiveCode);
            return newSdo;
        }


        public List<FocusArea> getKeyResultsByOfficeId(Guid officeId, Guid strategicDirectionObjectiveId)
        {
            keyResult = new List<FocusArea>();
            List<FocusArea> fa = new List<FocusArea>();
            keyResult = db.FocusAreas.Where(k => k.StrategicDirectionObjectiveId == strategicDirectionObjectiveId).ToList();
            keyInterventionAreas = new List<KeyInterventionArea>();
            keyInterventionAreas = db.OfficeInterventionAreas.Where(o => o.amrefOfficeId == officeId).Select(i => i.KeyInterventionAreas).ToList();

            foreach (var item in keyInterventionAreas)
            {
                FocusArea f = new FocusArea();
                f = keyResult.Where(r => r.focusAreaId == item.focusAreaId).FirstOrDefault();
                if (f != null)
                {
                    fa.Add(f);
                }
            }
            fa.OrderBy(fs => fs.focusAreaCode);
            return fa;
        }
        public List<KeyInterventionArea> getInterventionAreasByOfficeId(Guid officeId, Guid focusAreaId)
        {
            keyInterventionAreas = new List<KeyInterventionArea>();
            keyInterventionAreas = db.OfficeInterventionAreas.Where(i => i.amrefOfficeId == officeId && i.KeyInterventionAreas.focusAreaId == focusAreaId).Select(a => a.KeyInterventionAreas).ToList();
            keyInterventionAreas.OrderBy(i => i.keyInterventionCode);
            return keyInterventionAreas;

        }
        public List<BusinessPlanStrategicDirection> getMainBusinesAreaByProgramId(Guid officeProgramId, Guid businessPlanId)
        {
            mainBusinessAreas = new List<BusinessPlanStrategicDirection>();

            List<Guid> interventionId = new List<Guid>();

            interventionId =db.ProgramInterventionAreas.Where(p=>p.officeProgramId==officeProgramId).Select(i=>i.keyInterventionAreaId).ToList();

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

        public List<FocusArea> getKeyResultByOfficeId(Guid officeId, Guid businessPlanId)
        {
            keyResult = new List<FocusArea>();
            keyInterventionAreas = new List<KeyInterventionArea>();

            keyInterventionAreas = db.OfficeInterventionAreas.Where(o => o.amrefOfficeId == officeId).Select(o => o.KeyInterventionAreas).ToList();

            foreach (var item in keyInterventionAreas)
            {
                FocusArea fa = new FocusArea();
                fa = db.FocusAreas.Find(item.focusAreaId);
                if (fa != null && !(keyResult.Contains(fa)))
                    {

                    keyResult.Add(fa);
                    }
            }

            keyResult.Distinct();
            keyResult.OrderBy(kr => kr.focusAreaCode);
            return keyResult;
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