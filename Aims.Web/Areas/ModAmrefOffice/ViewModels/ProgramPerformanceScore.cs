using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
   public  class ProgramPerformanceScore
    {
        public OfficeProgram officeProgram { get; set; }

        public Project project { get; set; }


        public int projectProgramaticPerformance { get; set; }

        public int projectFinancialPerformance { get; set; }
    }
}
