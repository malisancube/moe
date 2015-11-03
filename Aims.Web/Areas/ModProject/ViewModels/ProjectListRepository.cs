
namespace Aims.Areas.ModProject.ViewModels
{
    using Core;
    using Web;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using Aims.ViewModel;
    using Aims.Areas.ModProject.Models;
    using Aims.Models;
    using Aims.Areas.ModReport.ViewModels;

    public class ProjectListRepository : ProjectSecurityRepository , IProjectListRepository
    {
        private readonly IEntityRepository<Project> _projectRepository;
        private readonly IEntityRepository<ProjectStrategicDirection> _projectStrategicDirectionRepository;
        public  List<ProjectStrategicDirection> projectStrategicDirections;
       public  List<ProjectImplementingOffice> projectImplementingOffices;
     
        private AimsDataContext db = new AimsDataContext();
        public ReportUtils reportUtil = new ReportUtils();


        public ProjectListRepository(IEntityRepository<Project> projectRepository,
            IEntityRepository<ProjectStrategicDirection> projectStrategicDirectionRepository) : base(projectRepository)
        {
            _projectRepository = projectRepository;
            _projectStrategicDirectionRepository = projectStrategicDirectionRepository;
        }

        public List<Project> GetProjects()
        {
            projects = _projectRepository.GetAll().ToList();
            return projects;
        }

        public List<ProjectStrategicDirection> GetStrategicProjectDirection(Guid projectId)
        {
            projectStrategicDirections = _projectStrategicDirectionRepository.FindBy(s => s.projectId == projectId).ToList();
            return projectStrategicDirections;
        }

        public List<ProjectImplementingOffice> GetProjectImplementingOffice(Guid projectId)
        {
            projectImplementingOffices = new List<ProjectImplementingOffice>();
            projectImplementingOffices = db.ProjectImplementingOffices.Where(i => i.projectId.Equals(projectId)).ToList();

            return projectImplementingOffices;
        }
    }


}