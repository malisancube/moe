using Aims.Areas.ModProject.Models;
using Aims.Areas.ModProposal.Models;
using Aims.Models;
using Aims.Web.Areas.ModAmrefOffice.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
    public class ProgramDashboard
    {
        private AimsDataContext db = new AimsDataContext();

        public List<ProgramProposal> programProposals { get; set; }

        public List<ProgramProject>  programProjects { get; set; }

        public List<Project> missingProjectReports { get; set; }

        public List<Proposal> pipelineProposals { get; set; }

        public ProgramDashboard getProgramDashboard(Guid officeProgramId)
        {
            ProgramDashboard pd = new ProgramDashboard();

            pd.programProjects = db.ProgramProjects.Where(p => p.officeProgramId == officeProgramId).ToList();
            pd.programProposals = db.ProgramProposals.Where(p => p.officeProgramId == officeProgramId).ToList();

            return pd;
        }
    }
}