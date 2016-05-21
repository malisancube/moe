using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModAmrefOffice.Models;
using Aims.Models;
using Aims.Areas.ModLocation.Models;

namespace Aims.Areas.ModReport.Models
{
    public class ProjectReport
    {
        public List<Project> projects { get; set; }

        public List<ProjectStrategicDirection> strategicDirections { get; set; }

        public List<ProjectInnovation> innovations { get; set; }
        public List<ProjectImplementingOffice> implementingOffices { get; set; }
        public List<ProjectChallenge> Challenges { get; set; }
        public List<ProjectCountry> countryOfPresence { get; set; }
        public List<ProjectHeathSystemBlock> healthSystemBlocks { get; set; }
        public List<ProjectLesson> lessons { get; set; }
        public List<ProjectRecepientType> recepientTypes { get; set; }
        public List<ProjectStatus> statuses { get; set; }
        public List<ProjectAchievement> achievements { get; set; }
        public List<ProjectAnnualBudget> annualBudgets { get; set; }
        public List<ProjectDonor> donors { get; set; }
        public List<ProjectResearchQuestion> researchQuestions { get; set; }
        public List<ProjectSupportOffice> supportOffices { get; set; }
        public List<AmrefOffice> amrefOffices { get; set; }
        public List<Project> projectsExpiringWithinFy { get; set; }
        public ItemCount  itemCount { get; set; }
        private AimsDataContext db = new AimsDataContext();
        public List<Project> allProjectsByAmrefOffice { get; set; }
        public List<Country> countries { get; set; }
        

        public List<AmrefOffice> getAllProjectImplementingOffices()
        {
            amrefOffices = new List<AmrefOffice>();
            implementingOffices = new List<ProjectImplementingOffice>();
            implementingOffices = db.ProjectImplementingOffices.ToList();

            foreach (var item in implementingOffices)
            {
                if (!amrefOffices.Contains(item.AmrefOffices))
                {
                    amrefOffices.Add(item.AmrefOffices);
                }
            
                
            }
            amrefOffices.OrderBy(a => a.amrefOfficeName);
            return amrefOffices;
        }

        public List<String> getProjectCurrencyTypes(List<Project> projects)
        {
            List<String> currencyTypes = new List<String>();

            foreach (var project in projects)
            {
                  if (!currencyTypes.Contains(project.currencyType))
                    {
                        currencyTypes.Add(project.currencyType);
                    }
                

            }
            return currencyTypes;
        }

        public List<CurrencyAmount> getBudgetByCurrency(List<String> currency, List<Project> projects)
        {
            List<CurrencyAmount> ca = new List<CurrencyAmount>();


            foreach (var curr in currency)
            {
                        Double budgetSum = new Double();
                        CurrencyAmount c = new CurrencyAmount();
                        budgetSum = projects.Where(p => p.currencyType.Equals(curr)).ToList().Sum(p => p.totalBudget);
                        c.currencyType = curr;
                        c.amount = budgetSum;
                        ca.Add(c);
                   
                }

            
          return ca;
        }

        public ItemCount getProjectByImplementingOffices(Guid amrefOfficeId) 
        
        {
            itemCount = new ItemCount();
            amrefOffices = new List<AmrefOffice>();
            projects = new List<Project>();
            amrefOffices = (from aio in db.ProjectImplementingOffices where aio.amrefOfficeId.Equals(amrefOfficeId) select aio.AmrefOffices).ToList();
            foreach (var item in amrefOffices)
            {
                List<Project> p = new List<Project>();
                p = (from pr in db.ProjectImplementingOffices where pr.amrefOfficeId.Equals(item.Id) select pr.Projects).ToList();
                foreach (var proj in p)
                {
                    if (!projects.Contains(proj))
                    {
                        projects.Add(proj);
                    }
                }
                
            }
            
            projects=(from pio in db.ProjectImplementingOffices where pio.amrefOfficeId.Equals(amrefOfficeId) select pio.Projects).ToList();
            itemCount.itemName = db.AmrefOffices.Find(amrefOfficeId).amrefOfficeName;
            itemCount.currency = this.getProjectCurrencyTypes(projects);
            itemCount.itemNumber = projects.Count();
            itemCount.budget = this.getBudgetByCurrency(itemCount.currency, projects);
            
            return itemCount;
        }

        public ItemCount getProjectBySupportingOffices(Guid amrefOfficeId) 
        {
            itemCount = new ItemCount();
            amrefOffices = (from pso in db.ProjectSupportOffices where pso.amrefOfficeId.Equals(amrefOfficeId) select pso.AmrefOffices).ToList();
            projects = (from ps in db.ProjectSupportOffices where ps.amrefOfficeId.Equals(amrefOfficeId) select ps.Projects).ToList();
            itemCount.itemName = db.ProjectSupportOffices.Where(s => s.amrefOfficeId.Equals(amrefOfficeId)).FirstOrDefault().AmrefOffices.amrefOfficeName;
            itemCount.currency = this.getProjectCurrencyTypes(projects);
            itemCount.itemNumber = projects.Count();
            itemCount.budget = this.getBudgetByCurrency(itemCount.currency, projects);
            
            return itemCount;
        }

        public List<Project> getAllProjectsByAmrefOfficeId(Guid amrefOfficeId)
        {
            allProjectsByAmrefOffice = new List<Project>();
            List<Project> implOfficeProjects = new List<Project>();
            List<Project> supportOfficeProjects = new List<Project>();
            List<Project> allProjectsByOffice = new List<Project>();
            implOfficeProjects = (from p in db.ProjectImplementingOffices where p.amrefOfficeId.Equals(amrefOfficeId) select p.Projects).ToList();
            supportOfficeProjects = (from p in db.ProjectSupportOffices where p.amrefOfficeId.Equals(amrefOfficeId) select p.Projects).ToList();

            allProjectsByOffice.AddRange(implOfficeProjects);
            allProjectsByOffice.AddRange(supportOfficeProjects);

            foreach (var item in allProjectsByOffice)
            {
                if (!allProjectsByAmrefOffice.Contains(item))
                {
                    allProjectsByAmrefOffice.Add(item);
                }
            }

            return allProjectsByAmrefOffice;
        }
       
    //   
        public ItemCount getProjectBy { get; set; }
    }
}