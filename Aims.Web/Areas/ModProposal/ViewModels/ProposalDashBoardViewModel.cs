using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Web.Areas.ModProposal.ViewModels
{
    public class ProposalDashBoardViewModel
    {
        public ProposalDashBoardViewModel()
        {
            this.SuccessRates = new List<SuccessRateViewModel>();
            this.ProposalSubmittedSizes = new List<ProposalSubmittedSizeViewModel>();
            this.ProposalSubmittedAbsolutes = new List<ProposalSubmittedAbsoluteViewModel>();
            this.ProposalProjectDurations = new List<ProposalProjectDurationViewModel>();
        }

        public IList<SuccessRateViewModel> SuccessRates { get; set; }

        public IList<ProposalSubmittedSizeViewModel> ProposalSubmittedSizes { get; set; }

        public IList<ProposalSubmittedAbsoluteViewModel> ProposalSubmittedAbsolutes { get; set; }

        public IList<ProposalProjectDurationViewModel> ProposalProjectDurations { get; set; }
    }

    public class SuccessRateViewModel
    {
        public string Office { get; set; }
        public int TotalApplications { get; set; }
        public int SuccessfulApplications { get; set; }
        public int AwaitingResponse { get; set; }
        public int Rejected { get; set; }
        public double SuccessRate { get; set; }
    }


    public class ProposalSubmittedSizeViewModel
    {
        public string ApplicationSize { get; set; }

        public int NumberOfProjects { get; set; }

        public double Percentage { get; set; }
    }

    public class ProposalSubmittedAbsoluteViewModel
    {
        public string Office { get; set; }

        public int TotalApplications { get; set; }

        public int SuccessfulApplications { get; set; }

        public double AwaitingResonse { get; set; }
    }

    public class ProposalProjectDurationViewModel
    {
        public string Duration { get; set; }

        public int NumberOfProjects { get;set;}

        public double Percentage { get; set; }
    }
}
