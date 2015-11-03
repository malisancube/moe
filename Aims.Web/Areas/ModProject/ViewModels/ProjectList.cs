using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.ViewModel;
using Aims.Areas.ModProject.Models;
using Aims.Models;
using Aims.Areas.ModReport.ViewModels;
namespace Aims.Areas.ModProject.ViewModels
{
    using Core;
    using Web;

    public class ProjectList : ProjectSecurityRepository , IProjectList
    {
       public  List<ProjectStrategicDirection> projectStrategicDirections;
       public  List<ProjectImplementingOffice> projectImplementingOffices;
     
        private AimsDataContext db = new AimsDataContext();
        public ReportUtils reportUtil = new ReportUtils();
        public List<Project> getProjects()
        {
            projects = db.Projects.ToList();
            return projects;
        }

        public List<ProjectStrategicDirection> getStrategicProjectDirection(Guid projectId)
        {
            projectStrategicDirections = new List<ProjectStrategicDirection>();
            projectStrategicDirections = db.projectStrategicDirections.Where(s => s.projectId.Equals(projectId)).ToList();
            return projectStrategicDirections;
        
        }

        public List<ProjectImplementingOffice> getProjectImplementingOffice(Guid projectId)
        {
            projectImplementingOffices = new List<ProjectImplementingOffice>();
            projectImplementingOffices = db.ProjectImplementingOffices.Where(i => i.projectId.Equals(projectId)).ToList();

            return projectImplementingOffices;
        }

        public ProjectList(IEntityRepository<Project> projectRepository) : base(projectRepository)
        {
        }
    }


}