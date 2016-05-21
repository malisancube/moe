using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Web.Areas.ModProject.ViewModels
{

    public class ProjectResultsViewModel
    {
        public ProjectResultsViewModel()
        {
            this.PeopleTrained = new List<PeopleTrainedViewModel>();
            this.ComplianceIndicators = new List<ComplianceIndicatorViewModel>();
            this.QualityOfServices = new List<QualityOfServiceViewModel>();
            this.Outputs = new List<OutputStatementViewModel>();
            this.Challenges = new List<ChallengeViewModel>();
            this.Lessons = new List<LessonViewModel>();
            this.Outcomes = new List<OutcomeViewModel>();
            this.Achievements = new List<AchievementViewModel>();
            this.Innovations = new List<InnovationViewModel>();
            this.BestPractices = new List<BestPracticeViewModel>();
        }

        public IList<PeopleTrainedViewModel> PeopleTrained { get; set; }

        public IList<ComplianceIndicatorViewModel> ComplianceIndicators { get; set; }

        public IList<QualityOfServiceViewModel> QualityOfServices { get; set; }

        public IList<OutputStatementViewModel> Outputs { get; set; }

        public IList<ChallengeViewModel> Challenges { get; set; }

        public IList<LessonViewModel> Lessons { get; set; }

        public IList<OutcomeViewModel> Outcomes { get; set; }

        public IList<AchievementViewModel> Achievements { get; set; }

        public IList<InnovationViewModel> Innovations { get; set; }

        public IList<BestPracticeViewModel> BestPractices { get; set; }
    }

    public class PeopleTrainedViewModel
    {
        public string IndicatorName { get; set; }

        public int? Oct { get; set; }

        public int? Nov { get; set; }

        public int? Dec { get; set; }

        public int? Jan { get; set; }

        public int? Feb { get; set; }

        public int? Mar { get; set; }

        public int? Apr { get; set; }

        public int? May { get; set; }

        public int? Jun { get; set; }

        public int? Jul { get; set; }

        public int? Aug { get; set; }

        public int? Sep { get; set; }

    }

    public class QualityOfServiceViewModel
    {
        public string Name { get; set; }

        public string TypeOfOffice { get; set; }
    }

    public class ComplianceIndicatorViewModel
    {
        public string Name { get; set; }

        public string TypeOfOffice { get; set; }
    }

    public class OutputStatementViewModel
    {
        public string Statement { get; set; }

        public string Description { get; set; }

        public string Month { get; set; }
    }

    public class ChallengeViewModel
    {
        public string Challenge { get; set; }

        public string Description { get; set; }

        public string Month { get; set; }
    }

    public class LessonViewModel
    {
        public string Lesson { get; set; }
        public string Description { get; set; }
        public string Month { get; set; }
    }

    public class OutcomeViewModel
    {
        public string Outcome { get; set; }

        public string Description { get; set; }

        public string Month { get; set; }
    }

    public class AchievementViewModel
    {
        public string Achievement { get; set; }

        public string Description { get; set; }

        public string Month { get; set; }
    }

    public class InnovationViewModel
    {
        public string Innovation { get; set; }

        public string Description { get; set; }

        public string Month { get; set; }
    }

    public class BestPracticeViewModel
    {
        public string BestPractice { get; set; }

        public string Description { get; set; }

        public string Month { get; set; }
    }
}
