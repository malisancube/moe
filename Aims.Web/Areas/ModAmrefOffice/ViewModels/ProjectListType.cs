using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModReport.ViewModels;
using Aims.Models;
using Aims.Web.Areas.ModAmrefOffice.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
  public  class ProjectListType
    {
        private AimsDataContext db = new AimsDataContext();
        public List<Programme> programmes { get; set; }

        public List<Project> projects { get; set; }
        public AmrefOffice office { get; set; }

        public ProgrammeUtils ru { get; set; }

        public List<Project> programProjects { get; set; }

        public List<Programme> getProgramByOfficeId(Guid officeId)
        {
            programmes = new List<Programme>();

            programmes = db.OfficePrograms.Where(p => p.amrefOfficeId == officeId).Select(p => p.Programmes).ToList();

            return programmes;
            
        }

        public List<Project> getProgramProjects(Guid officeId, Guid programId)
            {
            ru = new ProgrammeUtils();
            programProjects = new List<Project>();
            FinancialYear fy = new FinancialYear();
            fy = ru.getCurrentFinancialYear();
            programProjects = db.ProgramProjects.Where(p => p.OfficePrograms.amrefOfficeId == officeId && p.OfficePrograms.programmeId == programId&& (p.Projects.endDate.Year - fy.endDate.Year) >= 0).Select(p => p.Projects).ToList();

            

            return programProjects;
                        
          }

        public List<Project> getAllProjects()
        {
            projects = new List<Project>();
            projects = db.Projects.ToList();
            foreach (var item in projects)
            {
                item.Persons = new Person();
                item.Persons = db.People.Where(p=>p.Id==item.personId).FirstOrDefault();
            }
            return projects;
        }
    }
}
