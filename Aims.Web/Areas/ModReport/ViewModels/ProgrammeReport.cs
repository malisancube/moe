using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models.Actuals;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModReport.Models;
using Aims.Models;
using DotNet.Highcharts;
using DotNet.Highcharts.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModReport.ViewModels
{
    public class ProgrammeReport:ProgrammeUtils
    {
        private AimsDataContext db = new AimsDataContext();

        public List<ItemCount> projectBySDCount{get;set;}
        public Highcharts projectBySdCharts { get; set; }
        public List<ItemCount> projectSupportingOfficeCount { get; set; }
       
        public List<ItemCount>  projectByHSBCount { get; set; }
        public Highcharts projectByHSBCharts { get; set; }
        public List<ItemCount> CountryOfficeProjectCount { get; set; }
        public Highcharts CountryOfficeProjectCountChart { get; set; }

        public List<ItemCount> SupportOfficeProjectCount { get; set; }
        public Highcharts SupportOfficeProjectCountChart { get; set; }
        
        public List<Project> getOpenProjectsInCurrentFinancialYear()
        {
            List<Project> projects = new List<Project>();
            FinancialYear fy = getCurrentFinancialYear();
            try
            {
                projects = (from p in db.Projects where (p.endDate.Year - fy.endDate.Year) >= 0 select p).ToList();
            }
             catch
            {
            
                projects = new List<Project>();

                return projects;

            }
            return projects;
        }

        public List<Project> getOpenProjectsInPreviousFinancialYear()
        {
            List<Project> projects = new List<Project>();
            FinancialYear fy = getPreviousFinancialYear();
            projects = (from p in db.Projects where (p.endDate.Year - fy.endDate.Year) >= 0 select p).ToList();
            try
            {
                projects = (from p in db.Projects where (p.endDate.Year - fy.endDate.Year) >= 0 select p).ToList();
            }
            catch
            {

                projects = new List<Project>();

                return projects;

            }
            return projects;
        }

        public ItemCount CurrentOpenProjects()
        {
            ItemCount projectCount = new ItemCount();
            FinancialYear fy=getCurrentFinancialYear();
            List<Project> openProjects =new List<Project>();
            openProjects=(from p in db.Projects where (p.endDate.Year - fy.endDate.Year) >= 0 select p).ToList();

            projectCount.itemName = fy.financialYearName;
            projectCount.itemNumber = openProjects.Count();

            return projectCount;
        
        }
        
        public ItemCount PreviousOpenProjects()
        {
            ItemCount projectCount = new ItemCount();
            FinancialYear fy = getCurrentFinancialYear();
            FinancialYear prevYear = new FinancialYear();
            prevYear = getPreviousFinancialYear();
            List<Project> openProjects = new List<Project>();
            openProjects = (from p in db.Projects where (p.endDate.Year - prevYear.endDate.Year) >= 0 select p).ToList();

            projectCount.itemName = prevYear.financialYearName;
            projectCount.itemNumber = openProjects.Count();

            return projectCount;

        }

        public ItemCount projectStartedInCurrentFy()
        {
            ItemCount projectCount = new ItemCount();
            FinancialYear fy = getCurrentFinancialYear();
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

        public ItemCount projectEndedInCurrentFy()
        {
            ItemCount projectCount = new ItemCount();
            FinancialYear fy = getCurrentFinancialYear();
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

        public ItemCount projectStartedInPreviousFy()
        {
            ItemCount projectCount = new ItemCount();
            FinancialYear fy = getPreviousFinancialYear();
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

        public ItemCount projectEndedInPreviousFy()
        {
            ItemCount projectCount = new ItemCount();
            FinancialYear fy = getPreviousFinancialYear();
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

        public ItemCount OpenProjectsInSD(Guid strategicDirectionId)
        {
            StrategicDirection sdirection = new StrategicDirection();
            List<Project> projectSd = new List<Project>();
            List<Project> openProjects = new List<Project>();
            List<Project> allProjects = new List<Project>();
            ItemCount ic = new ItemCount();
            sdirection = db.StrategicDirections.Find(strategicDirectionId);
            openProjects = getOpenProjectsInCurrentFinancialYear();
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

        public ItemCount openProjectsInHsb(Guid healthSystemBlockId)
        {
            HealthSystemBlock hsblock = new HealthSystemBlock();
            List<Project> projectHsb = new List<Project>();
            List<Project> openProjects = new List<Project>();
            List<Project> allProjects = new List<Project>();
            ItemCount ic = new ItemCount();
            hsblock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            openProjects = getOpenProjectsInCurrentFinancialYear();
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

        public ItemCount projectsInSandHsb(Guid strategicDirectionId, Guid healthSystemBlockId)
        {
            StrategicDirection sdirection=new StrategicDirection();
            HealthSystemBlock hsblock=new HealthSystemBlock();
            List<Project> projectSd = new List<Project>();
            List<Project> projectHsb = new List<Project>();
            List<Project> openProjects = new List<Project>();
            List<Project> allProjects = new List<Project>();
            ItemCount ic = new ItemCount();
            sdirection=db.StrategicDirections.Find(strategicDirectionId);
            hsblock=db.HealthSystemBlocks.Find(healthSystemBlockId);
            openProjects = getOpenProjectsInCurrentFinancialYear();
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

        public List<Project> ListopenProjectsBySdandHsb(Guid strategicDirectionId, Guid healthSystemBlockId)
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
            openProjects = getOpenProjectsInCurrentFinancialYear();
            List<Project> allSDProjects = new List<Project>();
            List<Project> allHsbProjects = new List<Project>();
            allSDProjects = (from sd in db.projectStrategicDirections where sd.strategicDirectionId.Equals(strategicDirectionId) select sd.Project).ToList();
            allHsbProjects = (from hsb in db.ProjectHeathSystemBlocks where hsb.healthSystemBlockId.Equals(healthSystemBlockId) select hsb.Project).ToList();
            foreach (var item in allSDProjects)
            {
                if (openProjects.Contains(item)&&allHsbProjects.Contains(item))
                {
                    projectSd.Add(item);
                }
            }

            foreach (var item in allHsbProjects)
            {
                if (openProjects.Contains(item)&&allSDProjects.Contains(item))
                {
                    projectHsb.Add(item);
                }
            }
            allProjects.AddRange(projectSd);
            allProjects.AddRange(projectHsb);
            allProjects.Distinct();

            return allProjects;
        }

        public List<Project> ListopenProjectsBySd(Guid strategicDirectionId)
        {
            StrategicDirection sdirection = new StrategicDirection();
            List<Project> projectSd = new List<Project>();
            List<Project> openProjects = new List<Project>();
            ItemCount ic = new ItemCount();
            sdirection = db.StrategicDirections.Find(strategicDirectionId);
            openProjects = getOpenProjectsInCurrentFinancialYear();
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

        public List<Project> ListopenProjectsByHsb(Guid healthSystemBlockId)
        {
            HealthSystemBlock hsblock = new HealthSystemBlock();
            List<Project> projectHsb = new List<Project>();
            List<Project> openProjects = new List<Project>();
            hsblock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            openProjects = getOpenProjectsInCurrentFinancialYear();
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

        public List<Project> ListprojectStartedInCurrentFy()
        {
            FinancialYear fy = getCurrentFinancialYear();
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

        public List<Project> ListprojectEndedInCurrentFy()
        {
            FinancialYear fy = getCurrentFinancialYear();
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

        public List<Project> ListprojectStartedInPreviousFy()
        {
            FinancialYear fy = getPreviousFinancialYear();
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

        public List<Project> ListprojectsEndedInPreviousFy()
        {
            FinancialYear fy = getPreviousFinancialYear();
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

        public List<ItemCount> globalIndicatorValues(Guid indicatorId)
        {
            FinancialYear fy = new FinancialYear();
            fy = getCurrentFinancialYear();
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

        public List<ItemCount> getProjectSDCount()
        {
            projectBySDCount = new List<ItemCount>();
            List<Project> projects = new List<Project>();
            projects = getOpenProjectsInCurrentFinancialYear();
            List<StrategicDirection> sd=new List<StrategicDirection>();
            sd=(from s in db.StrategicDirections where s.strategicDirectionStatus.Equals(true) select s).ToList();
            projects = getOpenProjectsInCurrentFinancialYear();
            
            List<ProjectStrategicDirection> projectStrategicDirections = new List<ProjectStrategicDirection>();
            
            foreach (var item in sd)
            {
                foreach (var project in projects)
                {
                    List<ProjectStrategicDirection> pss = new List<ProjectStrategicDirection>();
                    pss = (from d in db.projectStrategicDirections where d.projectId.Equals(project.Id) && d.strategicDirectionId.Equals(item.strategicDirectionId) select d).ToList();

                    if (pss != null)
                    {
                        projectStrategicDirections.AddRange(pss);
                    }
                }
            
            }

            foreach (var item in sd)
            {
                ItemCount ic = new ItemCount();
                ic.itemName = item.strategicDirectionName;
                ic.itemNumber = projectStrategicDirections.Where(s => s.strategicDirectionId.Equals(item.strategicDirectionId)).Count();
                projectBySDCount.Add(ic);
            }

            return projectBySDCount;
        }

        public List<ItemCount> getProjectHSBCount()
        {
            projectByHSBCount = new List<ItemCount>();
            List<Project> projects = new List<Project>();
            projects = getOpenProjectsInCurrentFinancialYear();
            List<HealthSystemBlock> hsb = new List<HealthSystemBlock>();
            hsb = (from s in db.HealthSystemBlocks where s.healthSystemBlockStatus.Equals(true) select s).ToList();
            projects = getOpenProjectsInCurrentFinancialYear();

            List<ProjectHeathSystemBlock> projectHealthSystemBlocks = new List<ProjectHeathSystemBlock>();

            foreach (var item in hsb)
            {
                foreach (var project in projects)
                {
                    List<ProjectHeathSystemBlock> pss = new List<ProjectHeathSystemBlock>();
                    pss = (from d in db.ProjectHeathSystemBlocks where d.projectId.Equals(project.Id) && d.healthSystemBlockId.Equals(item.healthSystemBlockId) select d).ToList();

                    if (pss != null)
                    {
                        projectHealthSystemBlocks.AddRange(pss);
                    }
                }

            }

            foreach (var item in hsb)
            {
                ItemCount ic = new ItemCount();
                ic.itemName = item.healthSystemBlockName;
                ic.itemNumber = projectHealthSystemBlocks.Where(s => s.healthSystemBlockId.Equals(item.healthSystemBlockId)).Count();
                projectByHSBCount.Add(ic);
            }

            return projectByHSBCount;
        }

        public List<ItemCount> getCountryOfficeProjectCount()
        {
            List<AmrefOffice> countryOffices = new List<AmrefOffice>();
            List<Project> projects = new List<Project>();
            List<ProjectImplementingOffice> projectImplementingOffice = new List<ProjectImplementingOffice>();
            countryOffices = (from c in db.ProjectImplementingOffices select c.AmrefOffices).ToList();
            CountryOfficeProjectCount = new List<ItemCount>();
            projects = getOpenProjectsInCurrentFinancialYear();

            foreach (var item in projects)
            {
                List<ProjectImplementingOffice> pio = new List<ProjectImplementingOffice>();
                pio = (from p in db.ProjectImplementingOffices where p.projectId.Equals(item.Id) select p).ToList();
                foreach(var p in pio)
                {
                    if(!projectImplementingOffice.Contains(p))
                    {
                projectImplementingOffice.Add(p);
                    }
                }
            }

            foreach (var item in countryOffices)
            {
                ItemCount ic = new ItemCount();

                ic.itemName = item.amrefOfficeName;
                ic.itemNumber = projectImplementingOffice.Where(i => i.amrefOfficeId.Equals(item.Id)).Count();

                CountryOfficeProjectCount.Add(ic);
            }

            return CountryOfficeProjectCount;

        }


        public List<ItemCount> getSupportOfficeProjectCount()
        {
            List<AmrefOffice> supportOffices = new List<AmrefOffice>();
            List<Project> projects = new List<Project>();
            List<ProjectSupportOffice> projectSupportOffice = new List<ProjectSupportOffice>();
            supportOffices = (from c in db.ProjectSupportOffices select c.AmrefOffices).Distinct().ToList();
            SupportOfficeProjectCount = new List<ItemCount>();
            projects = getOpenProjectsInCurrentFinancialYear();

            foreach (var item in projects)
            {
                List<ProjectSupportOffice> pio = new List<ProjectSupportOffice>();
                pio = db.ProjectSupportOffices.Where(p => p.projectId.Equals(item.Id)).ToList();
                projectSupportOffice.AddRange(pio);
            }

            foreach (var item in supportOffices)
            {
                ItemCount ic = new ItemCount();

                ic.itemName = item.amrefOfficeName;
                ic.itemNumber = projectSupportOffice.Where(i => i.amrefOfficeId.Equals(item.Id)).Count();

                CountryOfficeProjectCount.Add(ic);
            }

            return CountryOfficeProjectCount;

        }

        
            }
   
       
}