namespace Aims.Areas.ModProject.ViewModels
{
    public class ProjectDashBoardViewModel
    {


        public void Reload()
        {
            this.LoggedOnUserFullName = "Happiness Oruko";
            this.LoggedOnUserFirstName = "Happiness";
            this.LoggedOnUserJobTitle = "M&E Officer";
            this.LoggedOnUserLoginName = @"ke\happiness.oruko";

            this.NumberOfPendingTasks = 4;
            this.NumberOfCompletedTasks = 4;
            this.TotalNumberOfTasks = 8;

        }

        public string LoggedOnUserFullName { get; set; }
        public string LoggedOnUserFirstName { get; set; }
        public string LoggedOnUserLoginName { get; set; }
        public string LoggedOnUserJobTitle { get; set; }

        public int NumberOfPendingTasks { get; set; }
        public int NumberOfCompletedTasks { get; set; }
        public int TotalNumberOfTasks { get; set; }
    }
}