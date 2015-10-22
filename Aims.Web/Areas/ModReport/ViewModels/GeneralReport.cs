namespace Aims.Areas.ModReport.ViewModels
{
    using Aims.Models;

    public class GeneralReport
    {
        private AimsDataContext db = new AimsDataContext();
        public ProgrammeReport programmereport = new ProgrammeReport();
        public ProposalReport proposalreport = new ProposalReport();
    }
}