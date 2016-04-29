namespace Aims.Areas.ModProject.ViewModels
{
    using Aims.Models;
    using Models;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    public class ProjectDashBoardViewModel
    {
        private AimsDataContext db = new AimsDataContext();

        public List<ProjectActivity> projectActivies { get; set; }
        public List<ProjectMember> projectMembers { get; set; }

        public int pendingTasks;
        public int completedTasks;
        public int taskCount;

        public int getpendingTasks(Guid projectId)
        {
            pendingTasks = db.ProjectActivities.Where(p => p.projectId == projectId && (p.percentageComplete < 100 || p.done == false)).Count();
            return pendingTasks;
        }

        public int getCompletedTasks(Guid projectId)
        {
            pendingTasks = db.ProjectActivities.Where(p => p.projectId == projectId && (p.percentageComplete == 100 || p.done == true)).Count();
            return pendingTasks;
        }

        public int allProjectTasks(Guid projectId)
        {
            taskCount = db.ProjectActivities.Where(p => p.projectId == projectId).Count();
            return taskCount; 
        }
        public List<ProjectActivity> getProjectActivites(Guid projectId)
        {
            projectActivies = new List<ProjectActivity>();
            projectActivies = db.ProjectActivities.Where(p => p.projectId == projectId).ToList();
            return projectActivies;
        }

        public List<ProjectMember> getProjectMembers(Guid projectId)
        {
            projectMembers = new List<ProjectMember>();

            projectMembers = db.ProjectMembers.Where(m => m.projectId == projectId).ToList();

            return projectMembers;
        }

        //public ProjectDashBoardViewModel()
        //{
        //    ProjectActivities = new HashSet<ProjectActivitiesViewModel>();
        //    ProjectTeams = new HashSet<ProjectTeamViewModel>();
        //}


        //public void Reload()
        //{
        //    this.LoggedOnUserFullName = ""; //Current.User.Identity.Name.ToString();
        //    this.LoggedOnUserFirstName = "";
        //    this.LoggedOnUserJobTitle = "";
        //    this.LoggedOnUserLoginName = HttpContext.Current.User.Identity.Name.ToString();

        //    this.NumberOfPendingTasks = 4;
        //    this.NumberOfCompletedTasks = 4;
        //    this.TotalNumberOfTasks = 8;

        //    this.ProjectTeams = new HashSet<ProjectTeamViewModel>()
        //    {
        //        new ProjectTeamViewModel { Photo = "img/avatar1_small.jpg", Member = " ", Role = "Project Manager", TaskScore = 75},
        //        new ProjectTeamViewModel { Photo = "img/avatar1_small.jpg", Member = "", Role = "M&E Officer", TaskScore = 58},
        //        new ProjectTeamViewModel { Photo = "img/avatar1_small.jpg", Member = "", Role = "Project Officer", TaskScore = 67},
        //        new ProjectTeamViewModel { Photo = "img/avatar1_small.jpg", Member = "", Role = "Project Officer", TaskScore = 67},
        //        new ProjectTeamViewModel { Photo = "img/avatar1_small.jpg", Member = "", Role = "Project Assistant", TaskScore = 30}
        //    };

        //    this.ProjectActivities = new HashSet<ProjectActivitiesViewModel>()
        //    {
        //        new ProjectActivitiesViewModel {TaskName = "Develop Mid Term Evaluation tools", PersonResponsible = "Happiness Oruko", CompletionPercent = 80, DueDate = "10-0ct-2015"},
        //        new ProjectActivitiesViewModel {TaskName = "Prepare Donor Report for 2014/2015 FY", PersonResponsible = "Evalin Karijo", CompletionPercent = 75, DueDate = "10-0ct-2015"},
        //        new ProjectActivitiesViewModel {TaskName = "Submit Kibra MNCH Proposal", PersonResponsible = "Bennie Gilliam", CompletionPercent = 35, DueDate = "10-0ct-2015"}
        //    };
        //}

        public string LoggedOnUserFullName { get; set; }

        public string LoggedOnUserFirstName { get; set; }

        public string LoggedOnUserLoginName { get; set; }

        public string LoggedOnUserJobTitle { get; set; }

        public int NumberOfPendingTasks { get; set; }

        public int NumberOfCompletedTasks { get; set; }

        public int TotalNumberOfTasks { get; set; }

        public double ProfileCompletion { get; set; }

        public double TargetSettingCompletion { get; set; }

        public double ProgrammaticCompletion { get; set; }

        public double FinancialCompletion { get; set; }

        public double EvaluationsCompletion { get; set; }

        public double QualityOfServiceCompletion { get; set; }

        public double ComplianceCompletion { get; set; }

        public double TaskCompletion { get; set; }

        public string PublicationsCompletion { get; set; }

      //  public HashSet<ProjectActivitiesViewModel> ProjectActivities { get; set; }

       // public HashSet<ProjectTeamViewModel> ProjectTeams { get; set; }
    }

    //public class ProjectActivitiesViewModel
    //{
    //    public string TaskName { get; set; }

    //    public string PersonResponsible { get; set; }

    //    public string DueDate { get; set; }

    //    public double CompletionPercent { get; set; }

    //    public string Tag { get; set; }

    //    public bool Selected { get; set; }
    //}

    //public class ProjectTeamViewModel
    //{
    //    public string Photo { get; set; }

    //    public string Member { get; set; }

    //    public string Role { get; set; }

    //    public double TaskScore { get; set; }
    //}
}