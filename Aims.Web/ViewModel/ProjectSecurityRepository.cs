namespace Aims.ViewModel
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Areas.ModAmrefOffice.Models;
    using Areas.ModProject.Models;
    using Core;
    using Models;
    using Web;

    public class ProjectSecurityRepository : IProjectSecurityRepository
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private readonly UserManager um = new UserManager();
        public List<Project> projects = new List<Project>();
        private IEntityRepository<Project> _projectRepository;

        public ProjectSecurityRepository(IEntityRepository<Project> projectRepository)
        {
            _projectRepository = projectRepository;
        }


        public Person GetPersonfromLoginName(String loginName)
        {
            var loggedPerson = new Person();
            var simulated = new Person();
            var person = new Person();

            if (loginName == "")
            {
                loggedPerson.Id = Guid.NewGuid();
                loggedPerson.emailAddress = "anonymous.user@amref.org";
                loggedPerson.FirstMidName = "Anonymous";
                loggedPerson.FullName = "Anonymous User";
                loggedPerson.LastName = "User";
            }
            else
            {
                loggedPerson = db.People.Find(um.getPersonIdFromUserName(loginName));
            }

            simulated =
                db.Simulators.Where(s => s.adminId.Equals(loggedPerson.Id) && s.status.Equals(true))
                    .Select(s => s.Persons)
                    .FirstOrDefault();

            if (simulated != null)
            {
                person = simulated;
            }
            else
            {
                if (loginName.Equals("Oliver"))
                {
                    person = db.People.FirstOrDefault(p => p.emailAddress.Equals("oliver.mwalo@Amref.org"));
                }
                else
                    person = loggedPerson;
            }
            return person;
        }


        public List<Project> GetCountryAdminProjects(String LoginName)
        {
            var p = GetPersonfromLoginName(LoginName);
            var ao = new List<AmrefOffice>();
            var ps = new List<Project>();
            ao = (from caa in db.CountryAdmins where caa.personId.Equals(p.Id) select caa.AmrefOffices).ToList();

            foreach (var item in ao)
            {
                var project =
                    (from io in db.ProjectImplementingOffices
                        where io.amrefOfficeId.Equals(item.Id)
                        select io.Projects).ToList();
                foreach (var pt in project)
                {
                    if (!ps.Contains(pt))
                    {
                        ps.Add(pt);
                    }
                }
            }

            return ps;
        }

        public List<Project> GetProjectUserProjects(String LoginName)
        {
            var p = GetPersonfromLoginName(LoginName);
            var pug = new List<ProjectUserGroup>();
            var ps = new List<Project>();

            var project =
                (from io in db.ProjectUserGroups
                    where io.emailAddress.Equals(p.emailAddress) && io.approved
                    select io.Projects).ToList();
            var projectManagers = (from pm in db.Projects where pm.personId.Equals(p.Id) select pm).ToList();
            foreach (var m in projectManagers)
            {
                if (!ps.Contains(m))
                {
                    ps.Add(m);
                }
            }
            foreach (var pt in project.Where(pt => !ps.Contains(pt)))
            {
                ps.Add(pt);
            }
            return ps;
        }

        public bool CheckProjectCreateRight(String LoginName)
        {
            var createRight = false;
            var p = new Person();
            p = GetPersonfromLoginName(LoginName);
            var sa = new SuperAdmin();
            sa = db.SuperAdmins.FirstOrDefault(s => s.personId.Equals(p.Id));
            var pug = new ProjectUserGroup();
            pug = db.ProjectUserGroups.FirstOrDefault(psg => psg.emailAddress.Equals(p.emailAddress));
            if (sa != null)
            {
                createRight = true;
            }
            else if (pug != null)
            {
                //var r = new Guid();
                //r = (from g in db.ProjectUserGroups
                //    where g.projectUserGroupId.Equals(pug.projectUserGroupId) && g.approved.Equals(true)
                //    select g.GroupRoles.roleId).FirstOrDefault();
                //role = db.Roles.Find(r);

                //role = db.Roles.Find(r);

                //createRight = role.createRight;
            }
            return createRight;
        }

        public bool CheckProjectEditRight(String loginName, Guid projectId)
        {
            var editRight = false;
            var p = GetPersonfromLoginName(loginName);
            var sa = new SuperAdmin();
            var projectManager = new Person();
            var pj = new Project();

            var ha = new HQAdmin();
            ha = db.HQAdmins.FirstOrDefault(h => h.personId.Equals(p.Id));
            var amrefOffice = new AmrefOffice();
            var amrefOfficeId = new Guid();
            amrefOfficeId =
                (from o in db.ProjectImplementingOffices where o.projectId.Equals(projectId) select o.amrefOfficeId)
                    .FirstOrDefault();
            amrefOffice = db.AmrefOffices.Find(amrefOfficeId);
            var ca = new CountryAdmin();
            ca =
                db.CountryAdmins
                    .FirstOrDefault(c => c.amrefOfficeId.Equals(amrefOfficeId) && c.personId.Equals(p.Id));
            pj = db.Projects.FirstOrDefault(pp => pp.personId.Equals(p.Id) && pp.Id.Equals(projectId));
            sa = db.SuperAdmins.FirstOrDefault(s => s.personId.Equals(p.Id));
            var pug =
                db.ProjectUserGroups.FirstOrDefault(psg => psg.emailAddress.Equals(p.emailAddress) && psg.projectId.Equals(projectId));

            if (sa != null || pj != null)
            {
                editRight = true;
            }
            else if (ha != null)
            {
                editRight = true;
            }
            else if (ca != null)
            {
                editRight = true;
            }
            else if (pug != null)
            {
                //var r = new Guid();
                //r = (from g in db.ProjectUserGroups
                //    where g.projectUserGroupId.Equals(pug.projectUserGroupId) && g.approved.Equals(true)
                //    select g.GroupRoles.roleId).FirstOrDefault();
                //role = db.Roles.Find(r);

                //role = db.Roles.Find(r);
                ////role = pug.GroupRoles.Roles.Where(r=>r.editRight.Equals(true)).FirstOrDefault();
                //editRight = role != null;
            }
            return editRight;
        }

        public bool CheckProjectDeleteRight(String LoginName, Guid projectId)
        {
            var deleteRight = false;
            var p = GetPersonfromLoginName(LoginName);
            var sa = new SuperAdmin();
            sa = db.SuperAdmins.FirstOrDefault(s => s.personId.Equals(p.Id));
            var pug =
                db.ProjectUserGroups.FirstOrDefault(psg => psg.emailAddress.Equals(p.emailAddress) && psg.projectId.Equals(projectId));

            if (pug != null)
            {
                //var r = new Guid();
                //r = (from g in db.ProjectUserGroups
                //    where g.projectUserGroupId.Equals(pug.projectUserGroupId) && g.approved.Equals(true)
                //    select g.GroupRoles.roleId).FirstOrDefault();
                //role = db.Roles.Find(r);

                //role = db.Roles.Find(r);
                //deleteRight = role.deleteRight;
            }
            return deleteRight;
        }

        public bool AuthorizeProjectUserGroup(String LoginName, String actionType, Guid projectId)
        {
            var response = false;
            var person = new Person();
            var project = new Project();
            var sa = new SuperAdmin();
            var ca = new CountryAdmin();
            var ha = new HQAdmin();

            var countryProjects = new List<Project>();
            var userGroupProjects = new List<Project>();
            var allProjects = new List<Project>();

            person = GetPersonfromLoginName(LoginName);
            project = db.Projects.Find(projectId);
            sa = db.SuperAdmins.FirstOrDefault(u => u.personId.Equals(person.Id));
            countryProjects = GetCountryAdminProjects(LoginName);
            userGroupProjects = GetProjectUserProjects(LoginName);
            allProjects.AddRange(countryProjects);
            allProjects.AddRange(userGroupProjects);
            allProjects.Distinct();
            if (sa != null)
            {
                response = true;
            }
            else if (allProjects.Contains(project))

            {
                if (actionType.Equals("Create"))
                {
                    response = CheckProjectCreateRight(LoginName);
                }
                else if (actionType.Equals("Edit"))
                {
                    response = CheckProjectEditRight(LoginName, projectId);
                }
                else if (actionType.Equals("Delete"))
                {
                    response = CheckProjectDeleteRight(LoginName, projectId);
                }
            }
            return response;
        }

        Person IProjectSecurityRepository.GetPersonfromLoginName(string loginName)
        {
            return null;
        }
    }
}