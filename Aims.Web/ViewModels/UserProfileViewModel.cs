namespace Aims.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Aims.Models;

    public class UserProfileViewModel
    {
        public UserProfileViewModel()
        {
            this.Tasks = new List<TaskViewModel>();
        }

        public string LoggedOnUserFullName { get; set; }

        public string LoggedOnUserFirstName { get; set; }

        public string LoggedOnUserLoginName { get; set; }

        public string LoggedOnUserJobTitle { get; set; }

        public int NumberOfPendingTasks { get; set; }

        public int NumberOfCompletedTasks { get; set; }

        public int TotalNumberOfTasks { get; set; }

        public IList<TaskViewModel> Tasks { get; set; }
    }

    public class TaskViewModel
    {
        public string Title { get; set; }

        public int Progress { get; set; }
        
    }

}