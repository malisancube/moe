using Aims.Areas.ModAmrefOffice.Models;
using Aims.Models;
using Aims.Web.Areas.ModAmrefOffice.Models;
using Aims.Web.Areas.ModIndicator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModAmrefOffice.ViewModels
{
    public class OfficeCSA
    {
        private AimsDataContext db = new AimsDataContext();
        public AmrefOffice AmrefOffice { get; set; }

        public string countryCode { get; set; }

        public List<OfficeDepartment> departments { get; set; }
        public List<DepartmentIndicatorValue> departmentIndicatorValues { get; set; }


        public List<OfficeDepartment> getOfficeDepartments(Guid officeId)
        {
            departments = new List<OfficeDepartment>();

            departments = db.OfficeDepartments.Where(d => d.amrefOfficeId == officeId).ToList();

            return departments;
            
        }

        public List<DepartmentIndicatorValue> getdeptIndicatorValuesByOfficeid(Guid officeId)
        {

            departmentIndicatorValues = new List<DepartmentIndicatorValue>();
            departmentIndicatorValues = db.DepartmentIndicatorValues.Where(d => d.OfficeDepartments.amrefOfficeId == officeId).ToList();
            return departmentIndicatorValues;
        }

        public List<DepartmentIndicatorValue> getDeptIndicatorValuesByDeptId(Guid departmentOfficeId)
        {
            departmentIndicatorValues = new List<DepartmentIndicatorValue>();
            departmentIndicatorValues = db.DepartmentIndicatorValues.Where(d => d.OfficeDepartmentId == departmentOfficeId).ToList();

            return departmentIndicatorValues;
        }
    }
}