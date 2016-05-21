using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Models;
using Aims.Areas.ModProject.Models;

namespace Aims.ViewModel
{
    public class ActivityLogManager
    {
        AimsDataContext db = new AimsDataContext();
        UserManager usermanager = new UserManager();
        List<ActivityLog> logs = new List<ActivityLog>();
        public IEnumerable<ActivityLog> ProjectLog(string controllerName,string loginName)
        {
            Guid personId = usermanager.getPersonIdFromUserName(loginName);
            bool superAdmin = usermanager.authorizeSuperAdmin(loginName);
            string email = db.People.Find(personId).emailAddress;
            bool countryAdmin;
            Guid officeId;
            
            ProjectUserGroup projectManager;
            ProjectUserGroup projectAdmin;
            Guid id = Guid.Parse("CD90CB38-B064-4233-8FA1-CE4B5924EAFE");
            Guid checkId;
            Simulator sim = db.Simulators.Where(s => s.adminId == personId && s.status == true).FirstOrDefault();
            if (sim != null)
            {
                countryAdmin = usermanager.checkCountryAdmin(sim.personId);
                officeId = db.CountryAdmins.Where(c => c.personId == sim.personId).Select(c => c.amrefOfficeId).FirstOrDefault();
                projectManager = db.ProjectUserGroups.Where(p => p.emailAddress == sim.Persons.emailAddress && p.groupRoleId == id && p.approved == true).FirstOrDefault();
                projectAdmin = db.ProjectUserGroups.Where(p => p.Projects.personId == sim.personId).FirstOrDefault();
                checkId = sim.personId;
            }
            else
            {
                countryAdmin = usermanager.checkCountryAdmin(personId);
                officeId = db.CountryAdmins.Where(c => c.personId == personId).Select(c => c.amrefOfficeId).FirstOrDefault();
                projectManager = db.ProjectUserGroups.Where(p => p.emailAddress == email && p.groupRoleId == id && p.approved == true).FirstOrDefault();
                projectAdmin = db.ProjectUserGroups.Where(p => p.Projects.personId == personId).FirstOrDefault();
                checkId = personId;
            }
            if (superAdmin == true)
            {
                logs = logs.Where(a=>a.ObjectName==controllerName).OrderBy(a=>a.activityTime).ToList();
                
            }
            else
                if (countryAdmin == true)
                {

                    List<Project> projects = (from pi in db.ProjectImplementingOffices where pi.amrefOfficeId == officeId select pi.Projects).ToList();
                    foreach (var item in projects)
                    {
                        logs = logs.Where(a => a.ObjectName == controllerName && a.recordId==item.Id).OrderBy(a => a.activityTime).ToList();
                    }
                }
                else if (projectAdmin != null)
                {
                    List<Project> projects = (from pr in db.Projects where pr.personId == personId select pr).ToList();
                    foreach (var item in projects)
                    {
                        logs = logs.Where(a => a.ObjectName == controllerName && a.recordId == item.Id).OrderBy(a => a.activityTime).ToList();
                    }
                }
                else if (projectManager != null)
                {
                    List<Project> projects = (from pr in db.ProjectUserGroups where pr.emailAddress == email select pr.Projects).ToList();
                    foreach (var item in projects)
                    {
                        logs = logs.Where(a => a.ObjectName == controllerName && a.recordId == item.Id).OrderBy(a => a.activityTime).ToList();
                    }
                }
            return logs;
        }
    }
}