using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Areas.ModProject.Models;
using Aims.Models;
using Aims.Web.Areas.ModAmrefOffice.Models;
using Aims.Web.Areas.ModIndicator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
    class OfficeMEDashboard
    {
        public AimsDataContext db = new AimsDataContext();

        public AmrefOffice office { get; set; }
        public List<OfficeProgram> programs { get; set; }

        public List<ProgramProject> programProjects { get; set; }

        public List<Project> projectsPendingDataApproval { get; set; }

        public List<Project> projectsPendingTargetApproval { get; set; }

        public List<Project> projectsFullyApprovedData { get; set; }

        public List<OfficeIndicatorSubIndicator> OfficeIndicatorSubIndicators { get; set; }

        public List<Indicator> officeIndicators { get; set; }

        public List<OfficeProgram> getOfficePrograms(Guid officeId)
        {
            programs = new List<OfficeProgram>();
            programs = db.OfficePrograms.Where(p => p.amrefOfficeId == officeId).ToList();
            return programs;
        }
        
        public List<ProgramProject> getProgramProjects(Guid officeProgramId)
        {
            programProjects = new List<ProgramProject>();
            programProjects = db.ProgramProjects.Where(p => p.officeProgramId == officeProgramId).ToList();
            return programProjects;

        }

        public List<Project> getProjectsPendingDataApproval(Guid officeId)
        {
            List<Project> pendingApproval= new List<Project>();
            pendingApproval = db.ProjectIndicatorValues.Where(p => p.approved == false).Select(p => p.Projects).ToList();
            projectsPendingDataApproval = new List<Project>();
            List<Project> officeProjects = new List<Project>(); 
            officeProjects=db.ProjectImplementingOffices.Where(o => o.amrefOfficeId == officeId).Select(p => p.Projects).ToList();
            foreach (var item in officeProjects)
            {

                if (pendingApproval.Contains(item))
                {
                    projectsPendingDataApproval.Add(item);
                }
            }

            return projectsPendingDataApproval;
        }

        public List<Project> getProjectsPendingTargetApproval(Guid officeId)
        {
            projectsPendingTargetApproval = new List<Project>();
            List<Project> openTargets = new List<Project>();
            openTargets= db.MonthlyTargets.Where(t => t.targetClosed == false).Select(p => p.Projects).ToList();
            List<Project> officeProjects = new List<Project>();
            officeProjects = db.ProjectImplementingOffices.Where(o => o.amrefOfficeId == officeId).Select(p => p.Projects).ToList();
            foreach (var item in officeProjects)
            {
                if (openTargets.Contains(item))
                {
                    projectsPendingTargetApproval.Add(item);
                }
            }

            return projectsPendingTargetApproval;
        }

        public List<Project> getApprovedProjectData(Guid officeId)
        {
            projectsFullyApprovedData = new List<Project>();
            List<Project> officeProjects = new List<Project>();
            officeProjects = db.ProjectImplementingOffices.Where(o => o.amrefOfficeId == officeId).Select(p => p.Projects).ToList();
            List<Project> projectData = new List<Project>();
            projectData = db.ApproveProjectMonthlyActuals.Select(p => p.Projects).ToList();

            foreach (var item in projectData)
            {
                if (officeProjects.Contains(item))
                {
                    projectsFullyApprovedData.Add(item);
                }
            }

            return projectsFullyApprovedData;
        }
    }
}
