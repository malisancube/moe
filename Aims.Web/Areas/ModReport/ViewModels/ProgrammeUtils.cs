using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModReport.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModReport.ViewModels
{
    public class ProgrammeUtils:ReportUtils
    {
        private AimsDataContext db = new AimsDataContext();
        public List<Project> projects { get; set; }
        
        public bool projectStartsWithinFinancialYear(Guid projectId, Guid financialYearId)
        {
            bool response = false;

            FinancialYear fy = new FinancialYear();
            Project project = new Project();
            fy = db.FinancialYears.Find(financialYearId);
            project = db.Projects.Find(projectId);
            if (project.startDate.Month > 9)
            {
                if (project.startDate.Year == fy.startDate.Year)
                {
                    response = true;
                }
            }
            else if (project.startDate.Month <= 9)
            {
                if (project.startDate.Year == (fy.startDate.Year + 1))
                {
                    response = true;
                }
            }


            return response;

        }

        public bool projectEndsWithinFinancialYear(Guid projectId, Guid financialYearId)
        {
            bool response = false;

            FinancialYear fy = new FinancialYear();
            Project project = new Project();
            fy = db.FinancialYears.Find(financialYearId);
            project = db.Projects.Find(projectId);
            if (project.endDate.Month > 9)
            {
                if (project.endDate.Year == fy.startDate.Year)
                {
                    response = true;
                }
            }
            else if (project.endDate.Month <= 9)
            {
                if (project.endDate.Year == (fy.startDate.Year + 1))
                {
                    response = true;
                }
            }


            return response;

        }

        public List<StrategicDirection> projectStrategicDirections(Guid projectId)
        {
            return (from s in db.projectStrategicDirections where s.projectId.Equals(projectId) select s.StrategicDirections).ToList();
        }

        public List<HealthSystemBlock> projectHealthsystemBlocks(Guid projectId)
        {
            return (from h in db.ProjectHeathSystemBlocks where h.projectId.Equals(projectId) select h.HealthSystemBlock).ToList();
        }

        public List<AmrefOffice> projectImplementingOffices(Guid projectId)
        {

            return (from f in db.ProjectImplementingOffices where f.projectId.Equals(projectId) select f.AmrefOffices).ToList();
        }

        public List<Project> openProjects(Guid financialYearId)
        {
            ItemCount projectCount = new ItemCount();
            FinancialYear fy = db.FinancialYears.Find(financialYearId);
            List<Project> openProjects = new List<Project>();
            openProjects = (from p in db.Projects where (p.endDate.Year - fy.endDate.Year) >= 0 select p).ToList();
            return openProjects;
        }

        public List<Project> projectStartedInFinancialYear(Guid financialYearId)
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

            return openProjects;
        }

        public List<Project> projectsEndedInFinancialYear(Guid financialYearId)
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
            return openProjects;
        }
        
        public ItemCount projectBudgetPerFinancialYear(Guid financialYearId)
        {
            FinancialYear fy = new FinancialYear();
            ItemCount ic = new ItemCount();
            List<Project> openProjectPerFinancialYear = new List<Project>();
            List<string> currency = new List<string>();
            openProjectPerFinancialYear = openProjects(financialYearId);

            foreach (var item in openProjectPerFinancialYear)
            {
                if (!currency.Contains(item.currencyType))
                {
                    currency.Add(item.currencyType);
                }
            }

            foreach (var item in currency)
            {
                CurrencyAmount ca = new CurrencyAmount();
                ca.currencyType = item;
                ca.amount = openProjectPerFinancialYear.Where(p => p.currencyType.Equals(item)).Sum(p => p.totalBudget);
                ic.budget.Add(ca);
            }

            return ic;
        }

    }
}