using Aims.Areas.ModProject.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModMonitoring.Models;
using Aims.Areas.ModMonitoring.Models.Actuals;
using Aims.Areas.ModMonitoring.Models.Targets;

namespace Aims.Areas.ModReport.Models
{
    public class IndicatorReport
    {
        private AimsDataContext db=new AimsDataContext();
        public List<Project> allProjectsPerIndicator {get; set;}
        public List<Project> AllImplementingOfficeProjectsPerIndicator { get; set; }
        public List<Project> AllSupportingOfficeProjectsPerIndicator { get; set; }
        public List<Project> allTimeProjectsPerIndicator { get; set; }
        public List<MonthlyActual> indicatorPerformanceByImplementingOffice { get; set; }
        public List<MonthlyActual> indicatorPerformanceByImplementingOfficePerYear { get; set; }
        public List<MonthlyTarget> IndicatorTargetsByImplementingOffice { get; set; }

        public List<Project> getAllProjectsPerIndicator(Guid indicatorId, Guid financialYearId)
            {
                allProjectsPerIndicator = new List<Project>();
                List<Project> allProjects = new List<Project>();

                allProjects = (from ma in db.MonthlyActuals where ma.IndicatorDisaggregators.indicatorId.Equals(indicatorId) && ma.financialYearId.Equals(financialYearId) select ma.Projects).ToList();
                foreach (var item in allProjects)
                {
                    if (!allProjectsPerIndicator.Contains(item))
                    {
                        allProjectsPerIndicator.Add(item);
                    }
                }
        
                return allProjectsPerIndicator;
            }

        public List<Project> getAllImplementingOfficeProjectsPerIndicator(Guid indicatorId, Guid financialYearId, Guid amrefOfficeId)
            {
                List<Project> allcountryProjects=new List<Project>();
                AllImplementingOfficeProjectsPerIndicator=new List<Project>();
                allcountryProjects = (from c in db.ProjectImplementingOffices where c.amrefOfficeId.Equals(amrefOfficeId) select c.Projects).ToList();

                foreach (var item in allcountryProjects)
                {
                    List<Project> filterProjectsBySd = new List<Project>();
                    filterProjectsBySd=(from ma in db.MonthlyActuals where ma.financialYearId.Equals(financialYearId)&&ma.IndicatorDisaggregators.indicatorId.Equals(indicatorId)&&ma.projectId.Equals(item.Id) select ma.Projects).ToList();
                    foreach(var project in filterProjectsBySd)
                    {
                    if (!AllImplementingOfficeProjectsPerIndicator.Contains(project))
                    {
                        AllImplementingOfficeProjectsPerIndicator.Add(item);
                    }
                    }
                }

                return AllImplementingOfficeProjectsPerIndicator;
            }


        public List<Project> getAllSupportingOfficeProjectsPerIndicator(Guid indicatorId, Guid financialYearId, Guid amrefOfficeId)
        {
            List<Project> allcountryProjects = new List<Project>();
            AllSupportingOfficeProjectsPerIndicator = new List<Project>();
            allcountryProjects = (from c in db.ProjectSupportOffices where c.amrefOfficeId.Equals(amrefOfficeId) select c.Projects).ToList();

            foreach (var item in allcountryProjects)
            {
                List<Project> filterProjectsBySd = new List<Project>();
                filterProjectsBySd = (from ma in db.MonthlyActuals where ma.financialYearId.Equals(financialYearId) && ma.IndicatorDisaggregators.indicatorId.Equals(indicatorId) && ma.projectId.Equals(item.Id) select ma.Projects).ToList();
                foreach (var project in filterProjectsBySd)
                {
                    if (!AllSupportingOfficeProjectsPerIndicator.Contains(project))
                    {
                        AllSupportingOfficeProjectsPerIndicator.Add(item);
                    }
                }
            }

            return AllSupportingOfficeProjectsPerIndicator;
        }
        
        public List<Project> getAllTimeProjectsPerIndicator(Guid indicatorId)

        {
            allTimeProjectsPerIndicator = new List<Project>();
            List<Project> allProjects = new List<Project>();
            allProjects = (from ma in db.MonthlyActuals where ma.IndicatorDisaggregators.indicatorId.Equals(indicatorId) select ma.Projects).ToList();
            foreach (var item in allProjects)
            {
                if (!allTimeProjectsPerIndicator.Contains(item))
                {
                    allTimeProjectsPerIndicator.Add(item);
                }
            }

                return allTimeProjectsPerIndicator;
        }

        public List<MonthlyActual> getindicatorPerformanceByImplementingOffice(Guid amrefOfficeId)
        {
            ProjectReport pr = new ProjectReport();
            List<Project> implOfficeProjects = pr.getAllProjectsByAmrefOfficeId(amrefOfficeId);
            List<MonthlyActual> ma = new List<MonthlyActual>();
            foreach (var item in implOfficeProjects)
            {
                indicatorPerformanceByImplementingOffice.AddRange((from m in db.MonthlyActuals where m.projectId.Equals(item.Id) select m).ToList());
            
            }

            return indicatorPerformanceByImplementingOffice;
        }

        public List<MonthlyActual> getIndicatorPerformanceByImplementingOfficePerYear(Guid amrefOfficeId, Guid financialYearId)
        {
            indicatorPerformanceByImplementingOffice = new List<MonthlyActual>();
            indicatorPerformanceByImplementingOffice = getindicatorPerformanceByImplementingOffice(amrefOfficeId);

            indicatorPerformanceByImplementingOfficePerYear = indicatorPerformanceByImplementingOffice.Where(ip => ip.financialYearId.Equals(financialYearId)).ToList();
            return indicatorPerformanceByImplementingOfficePerYear;
        }

        public List<MonthlyTarget> getIndicatorTargetsByImplementingOffice(Guid amrefOfficeId)
        {
            ProjectReport pr = new ProjectReport();
            List<Project> projectsPerOffice = pr.getAllProjectsByAmrefOfficeId(amrefOfficeId);

            foreach (var item in projectsPerOffice)
            { 
            
            }

            return IndicatorTargetsByImplementingOffice;
        }
    }
}