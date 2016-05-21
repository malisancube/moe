using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModIndicator.Models;
using Aims.Models;
using Aims.Web.Areas.ModIndicator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
    public class ProgramIndicatorViewModel
    {
        private AimsDataContext db = new AimsDataContext();
        public OfficeProgram officeProgram { get; set; }

        public Indicator primaryIndicator { get; set; }

        public List<Indicator> SubIndicators { get; set; }

        public List<ProgramIndicatorViewModel> getProgramIndicators(Guid officeProgramId)
        {
            List<ProgramMonitoringIndicator> pmi = new List<ProgramMonitoringIndicator>();
            List<ProgramIndicatorViewModel> ivm = new List<ProgramIndicatorViewModel>();
            pmi = db.ProgramMonitoringIndicators.Where(p => p.officeProgramId == officeProgramId).ToList();
            foreach (var item in pmi)
            {
                ProgramIndicatorViewModel v = new ProgramIndicatorViewModel();
               v.officeProgram = new OfficeProgram();
               v.officeProgram = db.OfficePrograms.Find(officeProgramId);
                v.primaryIndicator = new Indicator();
                  v.primaryIndicator=  item.Indicators;

                v.SubIndicators = new List<Indicator>();
                v.SubIndicators = db.ProgramIndicatorSubIndicators.Where(i => i.programMonitoringIndicatorId == item.Id).Select(i => i.SubIndicators).ToList();
                ivm.Add(v);
            }

            return ivm;
        }
    }
}
