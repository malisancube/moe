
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
        private readonly IEntityRepository<ProjectImplementingOffice> _projectImplementingOfficeRepository;

        public ReportUtils reportUtil = new ReportUtils();


        public ProjectListRepository(IEntityRepository<Project> projectRepository,
            IEntityRepository<ProjectStrategicDirection> projectStrategicDirectionRepository,
            IEntityRepository<ProjectImplementingOffice> projectImplementingOfficeRepository
            ) : base(projectRepository)
        {
            _projectRepository = projectRepository;
            _projectStrategicDirectionRepository = projectStrategicDirectionRepository;
            _projectImplementingOfficeRepository = projectImplementingOfficeRepository;
        }

        public List<Project> GetProjects()
        {
            // Todo: make this local for GC
            projects = _projectRepository.GetAll().ToList();
            return projects;
        }

        public List<ProjectStrategicDirection> GetStrategicProjectDirection(Guid projectId)
        {
            var projectStrategicDirections = _projectStrategicDirectionRepository.FindBy(s => s.projectId == projectId).ToList();
            return projectStrategicDirections;
        }

        public List<ProjectImplementingOffice> GetProjectImplementingOffice(Guid projectId)
        {
            var projectImplementingOffices = _projectImplementingOfficeRepository.FindBy(s => s.projectId == projectId).ToList();
            return projectImplementingOffices;
        }
    }


}