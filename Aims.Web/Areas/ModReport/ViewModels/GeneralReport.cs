using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Areas.ModReport.ViewModels
{
    public class GeneralReport
    {
        private AimsDataContext db = new AimsDataContext();
        public ProgrammeReport programmereport = new ProgrammeReport();
        public ProposalReport proposalreport = new ProposalReport();
    }
}