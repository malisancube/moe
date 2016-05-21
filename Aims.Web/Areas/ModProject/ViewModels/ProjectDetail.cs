using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModDonor.Models;
using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModLocation.Models;
using Aims.Areas.ModBusinessPlan.Models;
//using Aims.Areas.DocumentStorage.Models;
using Aims.Models;
using Aims.Areas.ModReport.ViewModels.Projects;
using Aims.Web.Areas.ModProject.Models;
using Aims.Web.Areas.ModAmrefOffice.Models;

namespace Aims.Areas.ModProject.ViewModels
{
    public class ProjectDetail
    {
        private AimsDataContext db = new AimsDataContext();

        public ProjectProfileReport projectProfileReport = new ProjectProfileReport();

        public Project project { get; set; }
       
        public List<Person> People { get; set; }

        public List<Programme> OfficeProgrammes { get; set; }

        public IEnumerable<ProjectAttribute> projectAttributes{get; set;}
        public IEnumerable<ProjectImplementingOffice> implementingOffices { get; set; }
        public IEnumerable<ProjectDonor> donors { get; set; }
        public IEnumerable<ProjectHeathSystemBlock> healthSystemBlocks { get; set; }
        public IEnumerable<ProjectLocation> locations { get; set; }
        public IEnumerable<ProjectPartner> projectPartners { get; set; }
        public IEnumerable<ProjectStrategicDirection> strategicDirections { get; set; }
        public IEnumerable<ProjectSupportOffice> supportOffices { get; set; }
        public IEnumerable<ProjectAnnualBudget> annualBudgets { get; set; }
        public IEnumerable<ProjectAchievement> projectAchievements { get; set; }
        public IEnumerable<ProjectChallenge> projectChallenges { get; set; }
        public IEnumerable<ProjectInnovation> projectInnovations { get; set; }
        public IEnumerable<ProjectObjective> projectObjectives { get; set; }
        public IEnumerable<ProjectOutcome> projectOutcomes { get; set; }
        public IEnumerable<ProjectOutput> projectOutputs { get; set; }
        public IEnumerable<ProjectResearchQuestion> projectResearchQuestions { get; set; }
        public IEnumerable<ProjectCountry> projectCountries { get; set; }
        public IEnumerable<ProjectLesson> projectLessons { get; set; }

        public List<ProjectMember> projectMembers { get; set; }
        public IEnumerable<ProjectCoRecepient> projectCoRecepients { get; set; }

        public List<Programme> projecProgrammes { get; set; }

        public List<ProjectRole> projectRoles { get; set; }
        public IEnumerable<FinancialYear> financialYears { get; set; }
        public List<Person> getAllPeople()
        {
            People = new List<Person>();

            People = db.People.ToList();

            return People;
        }


        public List<Programme> getProjectOfficeProgrammes(Guid amrefOfficeId, Guid projectId)
        {
            projecProgrammes = new List<Programme>();

            projecProgrammes = db.ProgramProjects.Where(p => p.OfficePrograms.amrefOfficeId == amrefOfficeId && p.projectId == projectId).Select(p=>p.OfficePrograms.Programmes).ToList();

            return projecProgrammes;
        }


        public List<Programme> getOfficeProgrammes(Guid officeId)
        {
            OfficeProgrammes = new List<Programme>();

            OfficeProgrammes = db.OfficePrograms.Where(p => p.amrefOfficeId == officeId).Select(p => p.Programmes).ToList();

            return OfficeProgrammes;
        }
        public List<ProjectRole> getAllProjectRoles()
        {
            projectRoles = new List<ProjectRole>();
            projectRoles = db.ProjectRoles.Where(r=>r.active==true).ToList();
            return projectRoles;
        }
        public IEnumerable<FinancialYear> getFinancialYears()
        {
            financialYears = db.FinancialYears.Where(f => f.financialYearStatus == true);

            return financialYears;
        }
        public List<ProjectMember> getProjectMembersByProjectId(Guid projectId)
        {
            projectMembers = new List<ProjectMember>();
            projectMembers = db.ProjectMembers.Where(m => m.projectId == projectId).ToList();

            return projectMembers;
        }

        public Project getProject(Guid projectId)
        {
            project = db.Projects.Find(projectId);
            return project;
        }

        public IEnumerable<ProjectCoRecepient> getProjectCoReceptientById(Guid projectId)
        {
            projectCoRecepients = db.ProjectCoRecepients.Where(p => p.ProjectId == projectId).AsEnumerable();


            return projectCoRecepients;




        }

        public IEnumerable<ProjectLesson> getProjectLessonsById(Guid projectId)
        {
            projectLessons = (from pa in db.ProjectLessons where pa.projectId.Equals(projectId) select pa).ToList();
            return projectLessons;

        }
        public IEnumerable<ProjectImplementingOffice> getImplementingOfficeById(Guid projectId)
        {
            implementingOffices = (from pi in db.ProjectImplementingOffices where pi.projectId.Equals(projectId) select pi).ToList();

            return implementingOffices;

        }
        
        public IEnumerable<ProjectDonor> getDonorById(Guid projectId)
        {
            donors = (from pd in db.ProjectDonors where pd.projectId.Equals(projectId) select pd).ToList();
            return donors;
        }
        public IEnumerable<ProjectHeathSystemBlock> getHealthSystemBlocksById(Guid projectId)
        {
            healthSystemBlocks = (from phs in db.ProjectHeathSystemBlocks where phs.projectId.Equals(projectId) select phs).ToList();
            return healthSystemBlocks;
        }
        public IEnumerable<ProjectLocation> getLocationById(Guid projectId)
        {
            locations = (from pl in db.ProjectLocations where pl.projectId.Equals(projectId) select pl).ToList();
            return locations;
        }
        public IEnumerable<ProjectPartner> getProjectPartnerById(Guid projectId)
        {
            projectPartners = (from pp in db.ProjectPartners where pp.projectId.Equals(projectId) select pp).ToList();
            return projectPartners;
        }
        public IEnumerable<ProjectStrategicDirection> getStrategicDirectionById(Guid projectId)
        {
            strategicDirections = (from ps in db.projectStrategicDirections where ps.projectId.Equals(projectId) select ps).ToList();
            return strategicDirections;
        }
        public IEnumerable<ProjectSupportOffice> getSupportOfficeById(Guid projectId)
        {
            supportOffices = (from ps in db.ProjectSupportOffices where ps.projectId.Equals(projectId) select ps).ToList();
            return supportOffices;
        }
        public IEnumerable<ProjectAnnualBudget> getAnnualBudgetById(Guid projectId)
        {
           
            annualBudgets = db.ProjectAnnualBudgets.Where(ab => ab.projectId == projectId).AsEnumerable();

            foreach (var item in annualBudgets)
            {
                item.FinancialYears = db.FinancialYears.Find(item.fincancialYearId);
            }

            return annualBudgets;
        }
        public IEnumerable<ProjectChallenge> getChallengesById(Guid projectId)
        {
            projectChallenges = db.ProjectChallenges.Where(pc => pc.projectId == projectId).ToList();
            return projectChallenges;
        }
        public IEnumerable<ProjectInnovation> getInnovationsById(Guid projectId)
        {
            projectInnovations = db.ProjectInnovations.Where(pi => pi.projectId == projectId).ToList();
            return projectInnovations;
        }
        public IEnumerable<ProjectCountry> getCountriesById(Guid projectId)
        {
            projectCountries = db.ProjectCountries.Where(pc => pc.projectId == projectId).ToList();
            return projectCountries;
        }
        public IEnumerable<ProjectObjective> getObjectivesById(Guid projectId)
        {
            projectObjectives = db.ProjectObjectives.Where(po => po.projectId == projectId).ToList();
            return projectObjectives;
        }
        public IEnumerable<ProjectOutcome> getOutcomesById(Guid projectId)
        {
            projectOutcomes = db.ProjectOutcomes.Where(po => po.projectId == projectId).ToList();
            return projectOutcomes;
        }
        public IEnumerable<ProjectOutput> getOutputsById(Guid projectId)
        {
            projectOutputs = db.ProjectOutputs.Where(po => po.projectId == projectId).ToList();
            return projectOutputs;
        }
        public IEnumerable<ProjectAchievement> getAchievementsById(Guid projectId)
        {
            projectAchievements = db.ProjectAchievements.Where(pa => pa.projectId == projectId).ToList();
            return projectAchievements;
        }
        public IEnumerable<ProjectResearchQuestion> getResearchQuestionsById(Guid projectId)
        {
            projectResearchQuestions = db.ProjectResearchQuestions.Where(pr => pr.projectId == projectId).ToList();
            return projectResearchQuestions;
        }
        public IEnumerable<ProjectAttribute> getProjectAttributesById(Guid projectId)
        {
            projectAttributes = db.ProjectAttributes.Where(pr => pr.projectId == projectId).ToList();
            return projectAttributes;
        }
            
    
    }
}