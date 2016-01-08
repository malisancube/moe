using Aims.Areas.ModAmrefOffice.Models;
using Aims.Models;
using Aims.Web.Areas.ModAmrefOffice.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
    
namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
    public class AmrefOfficeDetail
    {
        private AimsDataContext db = new AimsDataContext();
        public AmrefOffice amrefOffice { get; set; }
        public IEnumerable<OfficeDepartment> officeDepartments { get; set; }
        public IEnumerable<OfficeProgram> officePrograms { get; set; }

        

        public IEnumerable<OfficeDepartment> getOfficeDepartmentByOfficeId(Guid amrefOfficeId)
        {
            officeDepartments = new List<OfficeDepartment>();

            officeDepartments = db.OfficeDepartments.Where(d => d.amrefOfficeId == amrefOfficeId).AsEnumerable();

            return officeDepartments;
        }

        public IEnumerable<OfficeProgram> getOfficeProgramByOfficeId(Guid amrefOfficeId)
        {
            officePrograms = db.OfficePrograms.Where(p => p.amrefOfficeId == amrefOfficeId).AsEnumerable();

            return officePrograms;
        }

    }
}