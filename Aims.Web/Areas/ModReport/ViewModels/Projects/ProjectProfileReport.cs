using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModProject;
using Aims.Areas.ModProject.Models;
using Aims.Models;
using Aims.Areas.ModReport.Models;
using Aims.Areas.ModBusinessPlan.Models;

namespace Aims.Areas.ModReport.ViewModels.Projects
{
    public class ProjectProfileReport:ReportUtils
    {
       private AimsDataContext db = new AimsDataContext();

       public Project project { get; set; }
       public int? donors;
       public int? partners;
       public int? implementingOffices;
       public int? SupportingOffices;
       public int? strategicDirections;
       public int? healthSystemBlocks;
       public int? beneficiaryCountries;
       public int? locations;
       public int? objectives;
       public int? outcomes;
       public int? outputs;
       public int? achievements;
       public int? challenges;
       public int? innovations;
       public int? researchQuestions;
       public int? lessons;


        public ProjectProfileReport checkProfileCompleteness(Guid projectId)
        {
            ProjectProfileReport prr = new ProjectProfileReport();
            prr.project = db.Projects.Find(projectId);
            prr.donors = db.ProjectDonors.Where(d => d.projectId.Equals(projectId)).Count();
            prr.partners = db.ProjectPartners.Where(d => d.projectId.Equals(projectId)).Count();
            prr.implementingOffices = db.ProjectImplementingOffices.Where(d => d.projectId.Equals(projectId)).Count();
            prr.SupportingOffices = db.ProjectSupportOffices.Where(d => d.projectId.Equals(projectId)).Count();
            prr.strategicDirections = db.projectStrategicDirections.Where(d => d.projectId.Equals(projectId)).Count();
            prr.healthSystemBlocks = db.ProjectHeathSystemBlocks.Where(d => d.projectId.Equals(projectId)).Count();
            prr.beneficiaryCountries = db.ProjectCountries.Where(d => d.projectId.Equals(projectId)).Count();
            prr.locations = db.ProjectLocations.Where(d => d.projectId.Equals(projectId)).Count();
            prr.objectives = db.ProjectObjectives.Where(d => d.projectId.Equals(projectId)).Count();
            prr.outcomes = db.ProjectOutcomes.Where(d => d.projectId.Equals(projectId)).Count();
            prr.outputs = db.ProjectOutputs.Where(d => d.projectId.Equals(projectId)).Count();
            prr.achievements = db.ProjectAchievements.Where(d => d.projectId.Equals(projectId)).Count();
            prr.challenges = db.ProjectChallenges.Where(d => d.projectId.Equals(projectId)).Count();
            prr.innovations = db.ProjectInnovations.Where(d => d.projectId.Equals(projectId)).Count();
            prr.researchQuestions = db.ProjectResearchQuestions.Where(d => d.projectId.Equals(projectId)).Count();
            prr.lessons = db.ProjectLessons.Where(d => d.projectId.Equals(projectId)).Count();
            
            return prr;
        
        }

        public int projectProfilePercentageScore(Guid projectId)
        {
            int rawScore=new int();
            int totalScore = 16;
            int percentage = new int();

            ProjectProfileReport prr = new ProjectProfileReport();
            prr = checkProfileCompleteness(projectId);

            if (prr.donors > 0)
            {
                rawScore += 1;
            }
            if (prr.partners > 0)
            {
                rawScore += 1;
            }
            if (prr.implementingOffices > 0)
            {
                rawScore += 1;
            }
            if (prr.SupportingOffices > 0)
            {
                rawScore += 1;
            }
            if (prr.strategicDirections > 0)
            {
                rawScore += 1;
            }
            if (prr.healthSystemBlocks > 0)
            {
                rawScore += 1;
            }
            if (prr.beneficiaryCountries > 0)
            {
                rawScore += 1;
            }
            if (prr.locations > 0)
            {
                rawScore += 1;
            }
            if (prr.objectives > 0)
            {
                rawScore += 1;
            }
            if (prr.outcomes > 0)
            {
                rawScore += 1;
            }
            if (prr.outputs > 0)
            {
                rawScore += 1;
            }
            if (prr.achievements > 0)
            {
                rawScore += 1;
            }
            if (prr.challenges > 0)
            {
                rawScore += 1;
            }
            if (prr.innovations > 0)
            {
                rawScore += 1;
            }
            if (prr.researchQuestions > 0)
            {
                rawScore += 1;
            }
            if (prr.lessons > 0)
            {
                rawScore += 1;
            }

            percentage = Convert.ToInt32(rawScore * 100.0 / totalScore);

            return percentage;
        }

        public List<ProjectProfileReport> countryProfileCompleteness(Guid amrefOfficeId)
        {
            List<ProjectProfileReport> prr = new List<ProjectProfileReport>();
            List<Guid> projectIds = new List<Guid>();
           projectIds=db.ProjectImplementingOffices.Where(m=>m.amrefOfficeId.Equals(amrefOfficeId)).Select(p=>p.projectId).ToList();
           projectIds.Distinct();
            
            foreach (var item in projectIds)
            {
                ProjectProfileReport p = new ProjectProfileReport();

                p = checkProfileCompleteness(item);
                prr.Add(p);
            }

            return prr;
        }

        public List<ItemCount> CountryProjectPercentageScore(Guid amrefOfficeId)
        {
            List<ItemCount> ComplianceCount = new List<ItemCount>();
            List<Project> projects = new List<Project>();
            FinancialYear fy = getCurrentFinancialYear();
            ProgrammeUtils pu = new ProgrammeUtils();
            projects = pu.openProjects(fy.Id);
            

            foreach (var item in projects)
            {
                ItemCount ic = new ItemCount();
                ic.itemName = item.projectShortTitle;
                ic.itemNumber = projectProfilePercentageScore(item.Id);
                ComplianceCount.Add(ic);
            }

            return ComplianceCount;

        }
    }
}