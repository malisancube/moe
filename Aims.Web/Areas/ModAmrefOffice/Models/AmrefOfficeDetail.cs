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
        public AmrefOffice amrefOffice { get; set; }
        public IEnumerable<OfficeDepartment> officeDepartments { get; set; }

        public IEnumerable<OfficeProgram> officePrograms { get; set; }

        public IEnumerable<Programme> program { get; set; }

        public IEnumerable<Department> department { get; set; }

        public IEnumerable<Person> people { get; set; }

    }
}