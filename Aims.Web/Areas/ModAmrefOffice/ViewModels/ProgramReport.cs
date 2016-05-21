using Aims.Areas.ModAmrefOffice.Models;
using Aims.Models;
using Aims.Web.Areas.ModAmrefOffice.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
public     class ProgramReport
    {
        public OfficeProgram officeProgram { get; set; }
        public List<ProgramProject> programProjects { get; set; }
        public List<ProgramPerformanceScore> programScore { get; set; }
        private AimsDataContext db = new AimsDataContext();

        public ProgramReport(Guid officeProgramId)
        {
            officeProgram = new OfficeProgram();
            officeProgram = db.OfficePrograms.Find(officeProgramId);
            programProjects = db.ProgramProjects.Where(p => p.officeProgramId == officeProgramId).ToList();
            
        }

    }
}
