using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.Actuals;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModReport.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModReport.ViewModels
{
    public class FyProgrammeReport:ProgrammeUtils
    {
        private AimsDataContext db = new AimsDataContext();
        public List<Project> projects = new List<Project>();
        public List<AmrefOffice> allAmrefOffices { get; set; }
       
     
        public List<Project> getOpenProjectsInCurrentFinancialYear(Guid financialYearId)
        {
            List<Project> projects = new List<Project>();
            FinancialYear fy = db.FinancialYears.Find(financialYearId);
            projects = (from p in db.Projects where (p.endDate.Year - fy.endDate.Year) >= 0 select p).ToList();
            return projects;
        }

        public List<Project> getOpenProjectsInPreviousFinancialYear(Guid financialYearId)
        {
            List<Project> projects = new List<Project>();
            FinancialYear fy = getPreviousFinancialYear(financialYearId);
            projects = (from p in db.Projects where (p.endDate.Year - fy.endDate.Year) >= 0 select p).ToList();
            return projects;
        }

        public ItemCount CurrentOpenProjects(Guid financialYearId)
        {
            ItemCount projectCount = new ItemCount();
            FinancialYear fy = db.FinancialYears.Find(financialYearId);
            List<Project> openProjects = new List<Project>();
            openProjects = (from p in db.Projects where (p.endDate.Year - fy.endDate.Year) >= 0 select p).ToList();

            projectCount.itemName = fy.financialYearName;
            projectCount.itemNumber = openProjects.Count();

            return projectCount;

        }

        public ItemCount PreviousOpenProjects(Guid financialYearId)
        {
            ItemCount projectCount = new ItemCount();
            FinancialYear fy = db.FinancialYears.Find(financialYearId);
            FinancialYear prevYear = new FinancialYear();
            prevYear = getPreviousFinancialYear(financialYearId);
            List<Project> openProjects = new List<Project>();
            openProjects = (from p in db.Projects where (p.endDate.Year - prevYear.endDate.Year) >= 0 select p).ToList();

            projectCount.itemName = prevYear.financialYearName;
            projectCount.itemNumber = openProjects.Count();

            return projectCount;

        }

        public ItemCount projectStartedInCurrentFy(Guid financialYearId)
        {
            ItemCount projectCount = new ItemCount();
            FinancialYear fy = db.FinancialYears.Find(financialYearId);
            List<Project> openProjects = new List<Project>();
            List<Project> allProjects = new List<Project>();
            allProjects = (from p in db.Projects select p).ToList();
            foreach (var item in allProjects)
            {
                if (projectStartsWithinFinancialYear(item.Id, fy.Id) == true)
                {
                    openProjects.Add(item);
                }
            }
            projectCount.itemName = fy.financialYearName;
            projectCount.itemNumber = openProjects.Count();

            return projectCount;

        }

        public ItemCount projectEndedInCurrentFy(Guid financialYearId)
        {
            ItemCount projectCount = new ItemCount();
            FinancialYear fy = db.FinancialYears.Find(financialYearId);
            List<Project> openProjects = new List<Project>();
            List<Project> allProjects = new List<Project>();
            allProjects = (from p in db.Projects select p).ToList();
            foreach (var item in allProjects)
            {
                if (projectEndsWithinFinancialYear(item.Id, fy.Id) == true)
                {
                    if (!openProjects.Contains(item))
                    {
                        openProjects.Add(item);
                    }
                }
            }
            projectCount.itemName = fy.financialYearName;
            projectCount.itemNumber = openProjects.Count();

            return projectCount;

        }

        public ItemCount projectStartedInPreviousFy(Guid financialYearId)
        {
            ItemCount projectCount = new ItemCount();
            FinancialYear fy = getPreviousFinancialYear(financialYearId);
            List<Project> openProjects = new List<Project>();
            List<Project> allProjects = new List<Project>();
            allProjects = (from p in db.Projects select p).ToList();
            foreach (var item in allProjects)
            {
                if (projectStartsWithinFinancialYear(item.Id, fy.Id) == true)
                {
                    openProjects.Add(item);
                }
            }
            projectCount.itemName = fy.financialYearName;
            projectCount.itemNumber = openProjects.Count();

            return projectCount;

        }

        public ItemCount projectEndedInPreviousFy(Guid financialYearId)
        {
            ItemCount projectCount = new ItemCount();
            FinancialYear fy = getPreviousFinancialYear(financialYearId);
            List<Project> openProjects = new List<Project>();
            List<Project> allProjects = new List<Project>();

            allProjects = (from p in db.Projects select p).ToList();
            foreach (var item in allProjects)
            {
                if (projectEndsWithinFinancialYear(item.Id, fy.Id) == true)
                {
                    if (!openProjects.Contains(item))
                    {
                        openProjects.Add(item);
                    }
                }
            }
            projectCount.itemName = fy.financialYearName;
            projectCount.itemNumber = openProjects.Count();

            return projectCount;

        }


        public ItemCount OpenProjectsInSD(Guid strategicDirectionId, Guid financialYearId)
        {
            StrategicDirection sdirection = new StrategicDirection();
            List<Project> projectSd = new List<Project>();
            List<Project> openProjects = new List<Project>();
            List<Project> allProjects = new List<Project>();
            ItemCount ic = new ItemCount();
            sdirection = db.StrategicDirections.Find(strategicDirectionId);
            openProjects = getOpenProjectsInCurrentFinancialYear(financialYearId);
            List<Project> allSDProjects = new List<Project>();
            List<Project> allHsbProjects = new List<Project>();
            allSDProjects = (from sd in db.projectStrategicDirections where sd.strategicDirectionId.Equals(strategicDirectionId) select sd.Project).ToList();
            foreach (var item in allSDProjects)
            {
                if (openProjects.Contains(item))
                {
                    projectSd.Add(item);
                }
            }

            allProjects.AddRange(projectSd);
            allProjects.Distinct();

            ic.itemName = sdirection.strategicDirectionName;
            ic.itemNumber = allProjects.Count();

            return ic;

        }

        public ItemCount openProjectsInHsb(Guid healthSystemBlockId,Guid financialYearId)
        {
            HealthSystemBlock hsblock = new HealthSystemBlock();
            List<Project> projectHsb = new List<Project>();
            List<Project> openProjects = new List<Project>();
            List<Project> allProjects = new List<Project>();
            ItemCount ic = new ItemCount();
            hsblock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            openProjects = getOpenProjectsInCurrentFinancialYear(financialYearId);
            List<Project> allHsbProjects = new List<Project>();
            allHsbProjects = (from hsb in db.ProjectHeathSystemBlocks where hsb.healthSystemBlockId.Equals(healthSystemBlockId) select hsb.Project).ToList();

            foreach (var item in allHsbProjects)
            {
                if (openProjects.Contains(item))
                {
                    projectHsb.Add(item);
                }
            }
            allProjects.AddRange(projectHsb);
            allProjects.Distinct();

            ic.itemName = hsblock.healthSystemBlockName;
            ic.itemNumber = allProjects.Count();

            return ic;

        }

        public ItemCount projectsInSandHsb(Guid strategicDirectionId, Guid healthSystemBlockId, Guid financialYearId)
        {
            StrategicDirection sdirection = new StrategicDirection();
            HealthSystemBlock hsblock = new HealthSystemBlock();
            List<Project> projectSd = new List<Project>();
            List<Project> projectHsb = new List<Project>();
            List<Project> openProjects = new List<Project>();
            List<Project> allProjects = new List<Project>();
            ItemCount ic = new ItemCount();
            sdirection = db.StrategicDirections.Find(strategicDirectionId);
            hsblock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            openProjects = getOpenProjectsInCurrentFinancialYear(financialYearId);
            List<Project> allSDProjects = new List<Project>();
            List<Project> allHsbProjects = new List<Project>();
            allSDProjects = (from sd in db.projectStrategicDirections where sd.strategicDirectionId.Equals(strategicDirectionId) select sd.Project).ToList();
            allHsbProjects = (from hsb in db.ProjectHeathSystemBlocks where hsb.healthSystemBlockId.Equals(healthSystemBlockId) select hsb.Project).ToList();
            foreach (var item in allSDProjects)
            {
                if (openProjects.Contains(item))
                {
                    projectSd.Add(item);
                }
            }

            foreach (var item in allHsbProjects)
            {
                if (openProjects.Contains(item))
                {
                    projectHsb.Add(item);
                }
            }
            allProjects.AddRange(projectSd);
            allProjects.AddRange(projectHsb);
            allProjects.Distinct();

            ic.itemName = sdirection.strategicDirectionName + hsblock.healthSystemBlockName;
            ic.itemNumber = allProjects.Count();

            return ic;

        }

        public List<Project> ListopenProjectsBySdandHsb(Guid strategicDirectionId, Guid healthSystemBlockId,Guid financialYearId)
        {
            StrategicDirection sdirection = new StrategicDirection();
            HealthSystemBlock hsblock = new HealthSystemBlock();
            List<Project> projectSd = new List<Project>();
            List<Project> projectHsb = new List<Project>();
            List<Project> openProjects = new List<Project>();
            List<Project> allProjects = new List<Project>();
            ItemCount ic = new ItemCount();
            sdirection = db.StrategicDirections.Find(strategicDirectionId);
            hsblock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            openProjects = getOpenProjectsInCurrentFinancialYear(financialYearId);
            List<Project> allSDProjects = new List<Project>();
            List<Project> allHsbProjects = new List<Project>();
            allSDProjects = (from sd in db.projectStrategicDirections where sd.strategicDirectionId.Equals(strategicDirectionId) select sd.Project).ToList();
            allHsbProjects = (from hsb in db.ProjectHeathSystemBlocks where hsb.healthSystemBlockId.Equals(healthSystemBlockId) select hsb.Project).ToList();
            foreach (var item in allSDProjects)
            {
                if (openProjects.Contains(item) && allHsbProjects.Contains(item))
                {
                    projectSd.Add(item);
                }
            }

            foreach (var item in allHsbProjects)
            {
                if (openProjects.Contains(item) && allSDProjects.Contains(item))
                {
                    projectHsb.Add(item);
                }
            }
            allProjects.AddRange(projectSd);
            allProjects.AddRange(projectHsb);
            allProjects.Distinct();

            return allProjects;
        }

        public List<Project> ListopenProjectsBySd(Guid strategicDirectionId, Guid financialYearId)
        {
            StrategicDirection sdirection = new StrategicDirection();
            List<Project> projectSd = new List<Project>();
            List<Project> openProjects = new List<Project>();
            ItemCount ic = new ItemCount();
            sdirection = db.StrategicDirections.Find(strategicDirectionId);
            openProjects = getOpenProjectsInCurrentFinancialYear(financialYearId);
            List<Project> allSDProjects = new List<Project>();
            allSDProjects = (from sd in db.projectStrategicDirections where sd.strategicDirectionId.Equals(strategicDirectionId) select sd.Project).ToList();
            foreach (var item in allSDProjects)
            {
                if (openProjects.Contains(item))
                {
                    projectSd.Add(item);
                }
            }

            projectSd.Distinct();

            return projectSd;
        }

        public List<Project> ListopenProjectsByHsb(Guid healthSystemBlockId, Guid financialYearId)
        {
            HealthSystemBlock hsblock = new HealthSystemBlock();
            List<Project> projectHsb = new List<Project>();
            List<Project> openProjects = new List<Project>();
            hsblock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            openProjects = getOpenProjectsInCurrentFinancialYear(financialYearId);
            List<Project> allHsbProjects = new List<Project>();
            allHsbProjects = (from hsb in db.ProjectHeathSystemBlocks where hsb.healthSystemBlockId.Equals(healthSystemBlockId) select hsb.Project).ToList();

            foreach (var item in allHsbProjects)
            {
                if (openProjects.Contains(item))
                {
                    projectHsb.Add(item);
                }
            }
            projectHsb.Distinct();

            return projectHsb;

        }

        public List<Project> ListprojectStartedInCurrentFy(Guid financialYearId)
        {
            FinancialYear fy = db.FinancialYears.Find(financialYearId);
            List<Project> openProjects = new List<Project>();
            List<Project> allProjects = new List<Project>();
            allProjects = (from p in db.Projects select p).ToList();
            foreach (var item in allProjects)
            {
                if (projectStartsWithinFinancialYear(item.Id, fy.Id) == true)
                {
                    openProjects.Add(item);
                }
            }


            return openProjects;
        }

        public List<Project> ListprojectEndedInCurrentFy(Guid financialYearId)
        {
            FinancialYear fy = db.FinancialYears.Find(financialYearId);
            List<Project> openProjects = new List<Project>();
            List<Project> allProjects = new List<Project>();
            allProjects = (from p in db.Projects select p).ToList();
            foreach (var item in allProjects)
            {
                if (projectEndsWithinFinancialYear(item.Id, fy.Id) == true)
                {
                    if (!openProjects.Contains(item))
                    {
                        openProjects.Add(item);
                    }
                }
            }

            return openProjects;
        }

        public List<Project> ListprojectStartedInPreviousFy(Guid financialYearId)
        {
            FinancialYear fy = getPreviousFinancialYear(financialYearId);
            List<Project> openProjects = new List<Project>();
            List<Project> allProjects = new List<Project>();
            allProjects = (from p in db.Projects select p).ToList();
            foreach (var item in allProjects)
            {
                if (projectStartsWithinFinancialYear(item.Id, fy.Id) == true)
                {
                    openProjects.Add(item);
                }
            }
            return openProjects;
        }

        public List<Project> ListprojectsEndedInPreviousFy(Guid financialYearId)
        {
            FinancialYear fy = getPreviousFinancialYear(financialYearId);
            List<Project> openProjects = new List<Project>();
            List<Project> allProjects = new List<Project>();

            allProjects = (from p in db.Projects select p).ToList();
            foreach (var item in allProjects)
            {
                if (projectEndsWithinFinancialYear(item.Id, fy.Id) == true)
                {
                    if (!openProjects.Contains(item))
                    {
                        openProjects.Add(item);
                    }
                }
            }
            return openProjects;
        }

        public List<Indicator> globalIndicators()
        {
            List<Indicator> indicators = new List<Indicator>();
            indicators = db.Indicators.Where(i => i.globalUse == true).ToList();
            return indicators;
        }

        public List<ItemCount> globalIndicatorValues(Guid indicatorId, Guid financialYearId)
        {
            FinancialYear fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            List<MonthlyActual> monthlyActual = new List<MonthlyActual>();
            monthlyActual = (from ma in db.MonthlyActuals where ma.IndicatorDisaggregators.Indicators.Id.Equals(indicatorId) && ma.financialYearId.Equals(fy.Id) select ma).ToList();
            List<string> disaggregators = (from ma in db.MonthlyActuals where ma.IndicatorDisaggregators.Indicators.Id.Equals(indicatorId) && ma.financialYearId.Equals(fy.Id) select ma.IndicatorDisaggregators.Disaggregators.disaggregatorDescription).Distinct().ToList();
            List<ItemCount> indicatorValues = new List<ItemCount>();
            foreach (var item in disaggregators)
            {
                ItemCount ic = new ItemCount();
                ic.itemName = item;
                indicatorValues.Add(ic);

            }

            foreach (var item in monthlyActual)
            {
                foreach (var disaggregator in item.IndicatorDisaggregators.Disaggregators.disaggregatorDescription)
                {
                    foreach (var val in indicatorValues)
                    {
                        if (val.itemName.Equals(disaggregators))
                        {
                            val.itemNumber += item.Indicatorvalue.Value;
                        }
                    }
                }
            }

            return indicatorValues;
        }
       
     }
}