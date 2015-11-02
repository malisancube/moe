using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModProject.Models;
using Aims.Core;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.ViewModel
{
    using Web;

    public class ProjectSecurity : IProjectSecurity
    {
        private AimsDataContext db = new AimsDataContext();
        private UserManager um = new UserManager();
        public List<Project> projects = new List<Project>();
        private IEntityRepository<Project> _projectRepository;

        public ProjectSecurity(IEntityRepository<Project> projectRepository)
        {
            this._projectRepository = projectRepository;
        }


        public Person getPersonfromLoginName(String LoginName)
            {
                
            Person loggedPerson = new Person();
            Person simulated = new Person();
            Person person = new Person();

            if (LoginName == "")
            {
                loggedPerson.personId = Guid.NewGuid();
                loggedPerson.emailAddress = "anonymous.user@amref.org";
                loggedPerson.FirstMidName = "Anonymous";
                loggedPerson.FullName = "Anonymous User";
                loggedPerson.LastName = "User";
            }
            else
            {
                loggedPerson = db.People.Find(um.getPersonIdFromUserName(LoginName));
            }
           
            simulated = db.Simulators.Where(s => s.adminId.Equals(loggedPerson.personId) && s.status.Equals(true)).Select(s=>s.Persons).FirstOrDefault();
            
            if (simulated != null)
            {
                person = simulated;
            }
            else
            {
                if (LoginName.Equals("Oliver"))
                {
                    person = db.People.Where(p => p.emailAddress.Equals("oliver.mwalo@Amref.org")).FirstOrDefault();
                }
                else
                person = loggedPerson;
            }
            return person;
        
        }

       

        public List<Project> getCountryAdminProjects(String LoginName)
        {
            Person p = getPersonfromLoginName(LoginName);
            List<AmrefOffice> ao=new List<AmrefOffice>();
            List<Project> ps = new List<Project>();
            ao = (from caa in db.CountryAdmins where caa.personId.Equals(p.personId) select caa.AmrefOffices).ToList();

            if (ao != null)
            {
                foreach (var item in ao)
                {
                    List<Project> project = new List<Project>();
                    project=(from io in db.ProjectImplementingOffices where io.amrefOfficeId.Equals(item.amrefOfficeId) select io.Projects).ToList();
                    if (project != null)
                    {
                        foreach (var pt in project)
                        {
                            if (!ps.Contains(pt))
                            {
                                ps.Add(pt);
                            }
                        }
                    }
                }
            }

            return ps;
        }

        public List<Project> getProjectUserProjects(String LoginName)
        {
            Person p = getPersonfromLoginName(LoginName);
            List<ProjectUserGroup> pug = new List<ProjectUserGroup>();
            List<Project> ps = new List<Project>();
            List<Project> projectManagers = new List<Project>();

                    List<Project> project = new List<Project>();
                    project = (from io in db.ProjectUserGroups where io.emailAddress.Equals(p.emailAddress)&&io.approved==true select io.Projects).ToList();
                    projectManagers = (from pm in db.Projects where pm.personId.Equals(p.personId) select pm).ToList();
                    if (projectManagers != null)
                    {
                        foreach (var m in projectManagers)
                        {
                            if (!ps.Contains(m))
                            {
                                ps.Add(m);
                            }
                        }
                    }
            if (project != null)
                    {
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

        public bool checkProjectCreateRight(String LoginName)
        {
            bool createRight=false;
            Person p = new Person();
            p=getPersonfromLoginName(LoginName);
            SuperAdmin sa = new SuperAdmin();
            sa = db.SuperAdmins.Where(s => s.personId.Equals(p.personId)).FirstOrDefault();
            ProjectUserGroup pug = new ProjectUserGroup();
            pug=db.ProjectUserGroups.Where(psg => psg.emailAddress.Equals(p.emailAddress)).FirstOrDefault();
            Role role = new Role();
            if (sa != null)
            {
                createRight = true;
            }
            else 
                if (pug != null)
            {
                Guid r = new Guid();
                r = (from g in db.ProjectUserGroups where g.projectUserGroupId.Equals(pug.projectUserGroupId)&&g.approved.Equals(true) select g.GroupRoles.roleId).FirstOrDefault();
                role = db.Roles.Find(r);

                role = db.Roles.Find(r);
               
                if (role.createRight == true)
                {
                    createRight = true;
                }
                else
                {
                    createRight = false;
                }
            }
            return createRight;
        }

        public bool checkProjectEditRight(String LoginName, Guid projectId)
        {
            bool editRight=false;
            Person p = getPersonfromLoginName(LoginName);
            SuperAdmin sa = new SuperAdmin();
            Person projectManager = new Person();
            Project pj = new Project();

            HQAdmin ha = new HQAdmin();
            ha = db.HQAdmins.Where(h => h.personId.Equals(p.personId)).FirstOrDefault();
            AmrefOffice amrefOffice = new AmrefOffice();
            Guid amrefOfficeId = new Guid();
            amrefOfficeId=(from o in db.ProjectImplementingOffices where o.projectId.Equals(projectId) select o.amrefOfficeId).FirstOrDefault();
            amrefOffice = db.AmrefOffices.Find(amrefOfficeId);
            CountryAdmin ca = new CountryAdmin();
            ca = db.CountryAdmins.Where(c => c.amrefOfficeId.Equals(amrefOfficeId)&&c.personId.Equals(p.personId)).FirstOrDefault();
            pj = db.Projects.Where(pp => pp.personId.Equals(p.personId) && pp.Id.Equals(projectId)).FirstOrDefault();
            sa = db.SuperAdmins.Where(s => s.personId.Equals(p.personId)).FirstOrDefault();
            ProjectUserGroup pug = db.ProjectUserGroups.Where(psg => psg.emailAddress.Equals(p.emailAddress) && psg.projectId.Equals(projectId)).FirstOrDefault();
            Role role = new Role();

            if (sa != null||pj != null)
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
                Guid r = new Guid();
                r = (from g in db.ProjectUserGroups where g.projectUserGroupId.Equals(pug.projectUserGroupId) && g.approved.Equals(true) select g.GroupRoles.roleId).FirstOrDefault();
                role = db.Roles.Find(r);

                role = db.Roles.Find(r);
                //role = pug.GroupRoles.Roles.Where(r=>r.editRight.Equals(true)).FirstOrDefault();
                if (role != null)
                {
                    editRight = true;
                }
                else
                {
                    editRight = false;
                }
            }
            return editRight;
        }

        public bool checkProjectDeleteRight(String LoginName, Guid projectId)
        {
            bool deleteRight=false;
            Person p = getPersonfromLoginName(LoginName);
            SuperAdmin sa = new SuperAdmin();
            sa = db.SuperAdmins.Where(s => s.personId.Equals(p.personId)).FirstOrDefault();
            ProjectUserGroup pug = db.ProjectUserGroups.Where(psg => psg.emailAddress.Equals(p.emailAddress) && psg.projectId.Equals(projectId)).FirstOrDefault();
            Role role = new Role();
            
            if(pug!=null)
            {
                Guid r = new Guid();
                r = (from g in db.ProjectUserGroups where g.projectUserGroupId.Equals(pug.projectUserGroupId) && g.approved.Equals(true) select g.GroupRoles.roleId).FirstOrDefault();
                role = db.Roles.Find(r);

                role = db.Roles.Find(r);
                if (role.deleteRight == true)
            {
                deleteRight = true;
            }
            else
            {
                deleteRight = false;
            }
            }
            return deleteRight;
        }

        public bool authorizeProjectUserGroup(String LoginName, String actionType, Guid projectId)
        {
            bool response=false;
            Person person=new Person();
            Project project = new Project();
            SuperAdmin sa = new SuperAdmin();
            CountryAdmin ca = new CountryAdmin();
            HQAdmin ha = new HQAdmin();

            List<Project> countryProjects=new List<Project>();
            List<Project> userGroupProjects=new List<Project>();
            List<Project> allProjects = new List<Project>();
           
            person= getPersonfromLoginName(LoginName);
            project = db.Projects.Find(projectId);
            sa = db.SuperAdmins.Where(u => u.personId.Equals(person.personId)).FirstOrDefault();
            countryProjects = getCountryAdminProjects(LoginName);
            userGroupProjects = getProjectUserProjects(LoginName);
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
                    response = checkProjectCreateRight(LoginName);
                }
                else if (actionType.Equals("Edit"))
                {
                    response = checkProjectEditRight(LoginName, projectId);             
                }
                else if (actionType.Equals("Delete"))
                {
                    response = checkProjectDeleteRight(LoginName, projectId);
                }
            }
            return response;

        }

    }
}