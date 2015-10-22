using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModTraining.Models;
using Aims.Areas.ModProposal.Models;
using System.Data.Entity.Validation;
using System.Diagnostics;
//using System.Net.

namespace Aims.ViewModel
{
    public class UserManager
    {
        AimsDataContext db = new AimsDataContext();


        String rawName; // HttpContext.User.Identity.Name;
        String[] splitRawName;
        String username;
        String lastName;
        String firstName;
        String fullName;
        String emailAddress;
        Person person=new Person();
        Guid personId;
      
        
        Role role=new Role();

        public bool isUserCreated;
        public bool isUserGuest;
        public bool author;

       public Person createPersonFromLogin(String loginName) 
        {
            
         rawName = loginName;
            if (rawName.Contains("\\"))
            {
                splitRawName = rawName.Split(new String[] { "\\" }, StringSplitOptions.RemoveEmptyEntries);
                username = splitRawName[1];
                if (username.Equals("Oliver"))
                {
                    firstName = "Oliver";
                    lastName = "Mwalo";
                    fullName = firstName + " " + lastName;
                    emailAddress = username + "@amref.org";
                }
                else
                {
                    splitRawName = username.Split(new String[] { "." }, StringSplitOptions.RemoveEmptyEntries);

                    lastName = splitRawName[1];
                    firstName = splitRawName[0];
                    fullName = firstName + " " + lastName;
                    emailAddress = username + "@amref.org";
                }
                person.personId=Guid.NewGuid();
                person.LastName=lastName;
                person.FirstMidName=firstName;
                person.FullName=fullName;
                person.emailAddress = emailAddress;

            }
            else if (rawName.Equals("Oliver"))
            {
                firstName = "Oliver";
                lastName = "Mwalo";
                fullName = firstName + " " + lastName;
                emailAddress = firstName + "." + lastName + "@amref.org";

                person.personId = Guid.NewGuid();
                person.LastName = lastName;
                person.FirstMidName = firstName;
                person.FullName = fullName;
                person.emailAddress = emailAddress;
            }
            else if (rawName.Contains("@"))
            {
                splitRawName = rawName.Split(new String[] { "@" }, StringSplitOptions.RemoveEmptyEntries);
                username = splitRawName[0];
                splitRawName = username.Split(new String[] { "." }, StringSplitOptions.RemoveEmptyEntries);
                lastName = splitRawName[1];
                firstName = splitRawName[0];
                fullName = firstName + " " + lastName;
                emailAddress = username + "@amref.org";

                person.personId = Guid.NewGuid();
                person.LastName = lastName;
                person.FirstMidName = firstName;
                person.FullName = fullName;
                person.emailAddress = emailAddress;

            }

                return person;
                  
        }



       public bool UserExists(String emailAddress)
       {
           bool exists;

           var persn = db.People.Where(ps => ps.emailAddress.Equals(emailAddress)).ToList();
           if (persn.Count <= 0)
           {
               exists = false;
           }
           else
           {
               exists = true;
               //checkUserGuest(0LoginName);
           }
           return exists;
       }

       public void createUser(Person person)
       {


           try
           {
               db.People.Add(person);
               db.SaveChanges();
               // addUserToGroup(person.personId);
               // 
           }

           catch
           {
               db.People.Add(person);
               db.SaveChanges();
           }


       }

    public void addUserToGroup(Guid personId)
    {
        UserRole userRole = new UserRole();
        userRole.userRoleId = Guid.NewGuid();
        userRole.personId = personId;
        userRole.groupRoleId = Guid.Parse("6139DAD6-BE74-4193-9A10-8B3E54D98161");
        db.UserRoles.Add(userRole);
        db.SaveChanges();
    }
    public Person getLoginPerson(String loginName)
    {
        Person returnedPerson = new Person();
        Person creatP = createPersonFromLogin(loginName);
            // Todo : Uncomment this
        //var exist = db.People.Where(p=>p.emailAddress==creatP.emailAddress).FirstOrDefault();
        //if (exist !=null)
        //{
        //    Simulator ss = db.Simulators.Where(s => s.adminId == exist.personId && s.status == true).FirstOrDefault();
        //    if (ss == null)
        //    {
        //        returnedPerson = exist;
                
        //    }
        //    else
        //    {
        //        Person ppp = db.People.Single(p => p.personId == ss.personId);
        //        returnedPerson = ppp;
        //    }
           
        //}
        return returnedPerson;
        
    }
    public bool validateOnLogIn(String LoginName)
    {
        person=this.createPersonFromLogin(LoginName);
       // person = this.getLoginPerson(LoginName);
        bool userCreated=this.UserExists(person.emailAddress);
        if (userCreated.Equals(false))
        {
            createUser(person);
            addUserToGroup(person.personId);
            //  requestUserRights(person.emailAddress);
            // checkUserGuest(LoginName);

            return true;
        }
        else
        {
           return false;
        }
        
        
    }
    public Guid getPersonIdFromUserName(String LoginName)
    {
       // rawName = LoginName;
       person=this.createPersonFromLogin(LoginName);
      Person persn = this.getLoginPerson(LoginName);
            // Todo: Uncomment this
      //personId = db.People.Where(pp => pp.emailAddress.Equals(person.emailAddress)).Select(p => p.personId).FirstOrDefault();
        return personId;
        
                  
    }
    public bool checkUserGuest(String LoginName)
    {
        personId = this.getPersonIdFromUserName(LoginName);
        //bool guest;
        Guid grpRoleId=Guid.Parse("6139DAD6-BE74-4193-9A10-8B3E54D98161");
        //var userGuest = db.UserRoles.Where(ur => ur.personId == personId && ur.groupRoleId == grpRoleId).ToList();
        //if (userGuest.Count <= 0)
        //{
        //    isUserGuest = false;
        //}
        //else
        //{
        //    isUserGuest = true;
        //}
        return isUserGuest;
    }
    public bool checkUserSuperAdmin(String LoginName)
    {
        personId = this.getPersonIdFromUserName(LoginName);
        SuperAdmin superAdmin = db.SuperAdmins.Where(s => s.personId == personId).FirstOrDefault();
        if (superAdmin != null)
        {
            return true;
        }
        return false;
    }
    public GroupRole getUserGroupRoleByPersonId(Guid personId)
    {
        GroupRole grpRole = db.UserRoles.Where(ur => ur.personId == personId).Select(ur => ur.GroupRoles).FirstOrDefault();
        return grpRole;

    }

    public Role getRoleByGroupId(Guid groupRoleId)
    {
      //  role = db.GroupRoles.Where(gr => gr.groupRoleId == groupRoleId).Select(gr => gr.Roles.FirstOrDefault()).FirstOrDefault();
        return role;
    }

    public bool actionAuthorised(String actionType, Role role)
    {
        bool value=new bool();
        if (actionType.Equals("Edit"))
        {
            if (role.editRight == true)
            {
                value = true;
            }
            else if (role.editRight == false)
            {
                value = false;
            }
        }

        else if (actionType.Equals("Create"))
        {
            if (role.createRight == true)
            {
                value = true;
            }
            else if (role.createRight == false)
            {
                value = false;
            }
        }

        if (actionType.Equals("Delete"))
        {
            if (role.deleteRight == true)
            {
                value = true;
            }
            else if (role.deleteRight == false)
            {
                value = false;
            }
        }


        return value;

    }
    public bool projectUserExists(string emailAddress, Guid? id)
    {
        ProjectUserGroup pug = new ProjectUserGroup();
        bool exist=new bool();
        if (id != null)
        {
            pug = db.ProjectUserGroups.Where(pu => pu.emailAddress == emailAddress && pu.projectId == id && pu.approved==true).FirstOrDefault();
            if (pug != null)
            {
                exist = true;
            }
            else {
                exist = false;
            }
        }
        else
        {
            pug = db.ProjectUserGroups.Where(pu => pu.emailAddress == emailAddress && pu.approved == true).FirstOrDefault();
        if (pug != null)
        {
            exist= true;

        }
        else
        {
            exist = false;
        }
        }
        return exist;
    }
    public bool proposalUserExists(Guid personId)
    {
        Proposal prop = db.Proposals.Where(p => p.personId == personId).FirstOrDefault();
        if (prop != null)
        {
            return true;
        }
        else
        {
            return false;
        }
        
    }
    public GroupRole getProposalGroupRole(string emailAddress, Guid? id)
    {
        GroupRole pug = new GroupRole();
        if (id != null)
        {
            pug = db.ProposalUserGroups.Where(pu => pu.emailAddress == emailAddress && pu.proposalId == id && pu.approved == true).Select(pu => pu.GroupRoles).FirstOrDefault();
        }
        else
        {
            pug = db.ProposalUserGroups.Where(pu => pu.emailAddress == emailAddress && pu.approved == true).Select(pu => pu.GroupRoles).FirstOrDefault();
        }
        
        return pug;
    }
    public GroupRole getProjectGroupRole(string emailAddress,Guid? id)
    {
        GroupRole pug = new GroupRole();
        if (id != null)
        {
            pug = db.ProjectUserGroups.Where(pu => pu.emailAddress == emailAddress && pu.projectId == id && pu.approved == true).Select(pu => pu.GroupRoles).FirstOrDefault();
        }
        else
        {
            pug = db.ProjectUserGroups.Where(pu => pu.emailAddress == emailAddress && pu.approved == true).Select(pu => pu.GroupRoles).FirstOrDefault();
        }
        return pug;
    }
    public bool userProjectAdmin(Guid personId)
    {
        bool projectTrue;
        var project = db.Projects.Where(p => p.personId == personId).ToList();
        if (project.Count>0)
        {
            projectTrue = true;
        }
        else
        {
            projectTrue = false;
        }
        return projectTrue;
    }
    
       public bool authorizeMeModule(String moduleName, String LoginName, Guid? id)
    {
        person = this.getLoginPerson(LoginName);

        bool authorised = new bool();

            
            SuperAdmin superAdmin = db.SuperAdmins.Where(s => s.personId == person.personId).FirstOrDefault();
            HQAdmin hqAdmin = db.HQAdmins.Where(hq => hq.personId == person.personId).FirstOrDefault();
            CountryAdmin countryAdmin = db.CountryAdmins.Where(c => c.personId == person.personId).FirstOrDefault();
            Project pro = db.Projects.Where(p => p.personId == personId).FirstOrDefault();
            bool projectUser = this.projectUserExists(person.emailAddress, id);
            
            if (hqAdmin != null || superAdmin != null)
            {
                authorised = true;
            }
            if (countryAdmin != null)
            {
                if (moduleName == "IndicatorReportTemplateController" || moduleName == "ReportTemplateIndicatorController")
                {
                    authorised = true;
                }
                else
                    if (moduleName == "ProjectIndicatorReportTemplateController")
                    {
                        var amrefOfficeId = countryAdmin.amrefOfficeId;
                        List<Project> projects = (from pi in db.ProjectImplementingOffices where pi.amrefOfficeId == amrefOfficeId select pi.Projects).ToList();
                        foreach (var item in projects)
                        {
                            if (item.Id == id)
                            {
                                authorised = true;
                            }
                            else
                            {
                                authorised = false;

                            }
                        }
                    }

            }
            if (pro != null)
            {
                if (moduleName == "IndicatorReportTemplateController" || moduleName == "ReportTemplateIndicatorController")
                {
                    authorised = true;
                }
                else
                    if (moduleName == "ProjectIndicatorReportTemplateController")
                    {
                        var projects = db.Projects.Where(p => p.personId == personId).ToList();
                        foreach (var item in projects)
                        {

                            if (item.Id == id)
                            {
                                authorised = true;
                            }
                            else
                            {
                                authorised = false;

                            }
                        }

                    }
            }
            if (projectUser == true)
            {
                GroupRole grpRole = getProjectGroupRole(person.emailAddress, id);
                if (grpRole.groupRoleId == Guid.Parse("317B4F59-3E24-409D-A70D-E59266FA0F35") || grpRole.groupRoleId == Guid.Parse("CD90CB38-B064-4233-8FA1-CE4B5924EAFE"))
                {
                    if (moduleName == "IndicatorReportTemplateController" || moduleName == "ReportTemplateIndicatorController")
                    {
                        authorised = true;
                    }
                    else
                        if (moduleName == "ProjectIndicatorReportTemplateController")
                        {
                            var projects = db.ProjectUserGroups.Where(pu => pu.emailAddress == person.emailAddress).Select(pu => pu.projectId).ToList();
                            foreach (var item in projects)
                            {

                                if (item == id)
                                {
                                    authorised = true;
                                }
                  
                                else
                                {
                                    authorised = false;

                                }
                            }
                        }

                }
            }
           
       
        
        return authorised;
    }
    public bool authorizeSuperAdmin(String LoginName)
    {
        //person=this.createPersonFromLogin(LoginName);
        person = this.getLoginPerson(LoginName);
       
        SuperAdmin superAdmin = db.SuperAdmins.Where(s => s.personId == person.personId).FirstOrDefault();
        if (superAdmin != null)
        {
            return true;
        }
        else
        {
            return false;
        }

        
    }
    public bool authorizeHQAdmin(String LoginName)
    {
        //person=this.createPersonFromLogin(LoginName);
        person = this.getLoginPerson(LoginName);
        personId = db.People.Where(pp => pp.emailAddress.Equals(person.emailAddress)).Select(p => p.personId).FirstOrDefault();
        SuperAdmin superAdmin = db.SuperAdmins.Where(s => s.personId == person.personId).FirstOrDefault();
        HQAdmin hqAdmin = db.HQAdmins.Where(hq => hq.personId == person.personId).FirstOrDefault();
        if (hqAdmin !=null || superAdmin != null)
        {
            return true;
        }
        else
        {
            return false;
        }


    }
    public bool authorizeIndicatorManager(String LoginName)
    {
        //person=this.createPersonFromLogin(LoginName);
        person = this.getLoginPerson(LoginName);
        personId = db.People.Where(pp => pp.emailAddress.Equals(person.emailAddress)).Select(p => p.personId).FirstOrDefault();
        IndicatorManager indicatorManager = db.IndicatorManagers.Where(i => i.personId == person.personId).FirstOrDefault();
        SuperAdmin superAdmin = db.SuperAdmins.Where(s => s.personId == person.personId).FirstOrDefault();
        if (superAdmin != null || indicatorManager!=null)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool authorizeProposalModule(String LoginName, String actionType, Guid proposalId)
    {
        bool authorized=new bool();
        Person persn = this.getLoginPerson(LoginName);
        SuperAdmin superAdmin = db.SuperAdmins.Where(s => s.personId == persn.personId).FirstOrDefault();
        CountryAdmin countryAdmin = db.CountryAdmins.Where(c => c.personId == persn.personId).FirstOrDefault();
        HQAdmin hqAdmin = db.HQAdmins.Where(hq => hq.personId == persn.personId).FirstOrDefault();
        ProposalManager prom = db.ProposalManagers.Where(p => p.personId == persn.personId).FirstOrDefault();
        List<Proposal> proadmin=db.Proposals.Where(p=>p.personId==persn.personId && p.proposalId==proposalId).ToList();
        if (superAdmin != null || hqAdmin != null||prom!=null)
        {
            authorized = true;
        }
        else if (countryAdmin != null)
        {
            if (actionType == "Create")
            {
                authorized = true;
            }
            Guid amrefOfficeId = countryAdmin.amrefOfficeId;
            List<Proposal> proposals = (from pr in db.ProposalImplementingOffices where pr.amrefOfficeId == amrefOfficeId && pr.proposalId==proposalId select pr.Proposal).ToList();
            if (proposals.Count > 0)
            {
                foreach (var item in proposals)
                {
                    authorized = true;

                }
            }
            
        }
        else if (proadmin != null)
        {
            if (actionType == "Create")
            {
                authorized = true;
            }
            foreach (var item in proadmin)
            {
                authorized = true;
            }
        }
        else
        {
            authorized = false;
        }
         return authorized;
    }
   
    public bool authorizeUser(String moduleName, String LoginName, String actionType, Guid? id)
    {
        //person=this.createPersonFromLogin(LoginName);
        Person persn = this.getLoginPerson(LoginName);

        bool authorized=new bool();
        SuperAdmin superAdmin = db.SuperAdmins.Where(s => s.personId == persn.personId).FirstOrDefault();
        CountryAdmin countryAdmin = db.CountryAdmins.Where(c => c.personId == persn.personId).FirstOrDefault();
        HQAdmin hqAdmin = db.HQAdmins.Where(hq => hq.personId == persn.personId).FirstOrDefault();
        List<Project> pro = db.Projects.Where(p => p.personId == persn.personId && p.Id==id).ToList();
        List<Project> pug = pug = db.ProjectUserGroups.Where(p => p.emailAddress == persn.emailAddress && p.approved == true && p.projectId == id).Select(p=>p.Projects).ToList();
      

  
        if (superAdmin != null || hqAdmin!=null)
        {
            authorized = true;
        }
       
        else
            if (countryAdmin != null)
            {
                if (actionType == "Create")
                {
                    authorized = true;
                }
                else
                {
                    var amrefOfficeId = countryAdmin.amrefOfficeId;
                    List<Project> projects = (from pi in db.ProjectImplementingOffices where pi.amrefOfficeId == amrefOfficeId && pi.projectId == id select pi.Projects).ToList();
                    List<Proposal> proposals = (from pr in db.ProposalImplementingOffices where pr.amrefOfficeId == amrefOfficeId select pr.Proposal).ToList();

                    if (projects != null)
                    {

                        foreach (var item in projects)
                        {
                            authorized = true;
                        }



                    }
                }




            }
            else
                if (pro != null)
                {
                    //for each project get the 
                    
                        foreach (var item in pro)
                        {

                            GroupRole grpRole = db.GroupRoles.Find(Guid.Parse("CD90CB38-B064-4233-8FA1-CE4B5924EAFE"));
                            Role projectRole = db.Roles.Find(grpRole.roleId);
                            authorized = this.actionAuthorised(actionType, projectRole);
                        }
                    
                }
                else if (pug != null)
                {
                    foreach (var item in pug)
                    {
                        GroupRole grpRole = db.ProjectUserGroups.Where(pu => pu.emailAddress == persn.emailAddress && pu.projectId == item.Id).Select(pu => pu.GroupRoles).FirstOrDefault();
                        Role projectRole = db.Roles.Find(grpRole.roleId);
                        authorized = this.actionAuthorised(actionType, projectRole);
                    }
                }
               
                
      
        return authorized;
    }
    public bool authorizeCreateProject(String LoginName)
    {
        bool authorized = new bool();
        Person persn = this.getLoginPerson(LoginName);
        SuperAdmin superAdmin = db.SuperAdmins.Where(s=>s.personId==persn.personId).FirstOrDefault();
        HQAdmin hqAdmin = db.HQAdmins.Where(h => h.personId == persn.personId).FirstOrDefault();
        CountryAdmin countryAd = db.CountryAdmins.Where(c => c.personId == persn.personId).FirstOrDefault();
        Project project = db.Projects.Where(p => p.personId == persn.personId).FirstOrDefault();
        Guid id = Guid.Parse("CD90CB38-B064-4233-8FA1-CE4B5924EAFE");
        ProjectUserGroup pug = db.ProjectUserGroups.Where(pu => pu.emailAddress == persn.emailAddress && pu.groupRoleId == id && pu.approved == true).FirstOrDefault();
        if (superAdmin != null || hqAdmin != null || countryAd != null || project != null || pug != null)
        {
            authorized = true;
        }
        else
        {
            authorized = false;
        }
        return authorized;
    }

    public bool checkSuperAdmin(Guid personId)
    {
        bool superAdmin;
        SuperAdmin sa = db.SuperAdmins.Where(s => s.personId == personId).FirstOrDefault();
        if (sa != null)
        {
            superAdmin = true;
        }
        else
        {
            superAdmin = false;
        }
        return superAdmin;
    }
    public bool checkHQAdmin(Guid personId)
    {
        bool userHq;
        HQAdmin hqAdmin = db.HQAdmins.Where(hq => hq.personId == personId).FirstOrDefault();
        if (hqAdmin != null)
        {
            userHq = true;
        }
        else
        {
            userHq = false;
        }
        return userHq;
    }
    public bool checkCountryAdmin(Guid pId)
    {
        bool countryAdmin;
        CountryAdmin ca = db.CountryAdmins.Where(c => c.personId == pId).FirstOrDefault();
        if (ca != null)
        {
            countryAdmin = true;
        }
        else
        {
            countryAdmin = false;
        }
        return countryAdmin;
    }
    public bool checkTrainingAdmin(Guid personId)
    {
        bool userTrainingAdmin;
        TrainingAdmin ta = db.TrainingAdmins.Where(t => t.personId == personId).FirstOrDefault();
        if (ta != null)
        {
            userTrainingAdmin = true;
        }
        else
        {
            userTrainingAdmin = false;
        }
        return userTrainingAdmin;
    }
    public bool checkIndicatorManager(Guid personId)
    {
        bool indicatorManager;
        IndicatorManager im = db.IndicatorManagers.Where(i => i.personId == personId).FirstOrDefault();
        if (im != null)
        {
            indicatorManager = true;
        }
        else
        {
            indicatorManager = false;
        }
        return indicatorManager;
    }
    public bool checkManagementUnitAdmin(Guid personId)
    {
        bool managementUnitAdmin;
        ManagementUnitAdmin mua = db.ManagementUnitAdmins.Where(m => m.personId == personId).FirstOrDefault();
        if (mua != null)
        {
            managementUnitAdmin = true;
        }
        else
        {
            managementUnitAdmin = false;
        }
        return managementUnitAdmin;
    }
    public bool checkProposalManager(Guid personId)
    {
        bool proposalManager;
        ProposalManager pm = db.ProposalManagers.Where(p => p.personId == personId).FirstOrDefault();
        Proposal prop = db.Proposals.Where(p => p.personId == personId).FirstOrDefault();
        if (pm != null||prop!=null)
        {
            proposalManager = true;
        }
        else
        {
            proposalManager = false;
        }
        return proposalManager;
    }
    public bool checkProjectUser(Guid personId)
    {
        bool projectUser;

        string emailAddress = db.People.Find(personId).emailAddress;
          Project project=db.Projects.Where(pr=>pr.personId==personId).FirstOrDefault();
        ProjectUserGroup pug = db.ProjectUserGroups.Where(pu => pu.emailAddress == emailAddress).FirstOrDefault();
        if (project!=null||pug != null)
        {
            projectUser = true;
        }
        else
        {
            projectUser = false;
        }
        return projectUser;
    }
    public bool checkGuest(Guid personId)
    {
        bool guest;
         Guid grpRoleId=Guid.Parse("6139DAD6-BE74-4193-9A10-8B3E54D98161");
         UserRole user = db.UserRoles.Where(u => u.personId == personId && u.groupRoleId == grpRoleId).FirstOrDefault();
         if (user != null)
         {
             guest = true;
         }
         else
         {
             guest = false;
         }
         return guest;
    }
    public void deleteFromGuest(Guid personId)
    {
        UserRole user = db.UserRoles.Where(u => u.personId == personId).FirstOrDefault();
        db.UserRoles.Remove(user);
        db.SaveChanges();
    }
    public void deleteFromSuperAdmin(Guid personId)
    {
        SuperAdmin superadmin = db.SuperAdmins.Where(s => s.personId == personId).FirstOrDefault();
        db.SuperAdmins.Remove(superadmin);
        db.SaveChanges();
    }
    public void deleteFromHQAdmin(Guid personId)
    {
        HQAdmin hqadmin = db.HQAdmins.Where(h => h.personId == personId).FirstOrDefault();
        db.HQAdmins.Remove(hqadmin);
        db.SaveChanges();
    }
    public void deleteFromCountryAdmin(Guid personId)
    {
        CountryAdmin countryAdmin = db.CountryAdmins.Where(c => c.personId == personId).FirstOrDefault();
        db.CountryAdmins.Remove(countryAdmin);
        db.SaveChanges();
    }
    public void deleteFromTrainingAdmin(Guid personId)
    {
        TrainingAdmin trainingAdmin = db.TrainingAdmins.Where(t => t.personId == personId).FirstOrDefault();
        db.TrainingAdmins.Remove(trainingAdmin);
        db.SaveChanges();
    }
    public void deleteFromCourseManagement(Guid personId)
    {
        ManagementUnitAdmin mua = db.ManagementUnitAdmins.Where(m => m.personId == personId).FirstOrDefault();
        db.ManagementUnitAdmins.Remove(mua);
        db.SaveChanges();
    }
    public void deleteFromIndicatorManager(Guid personId)
    {
        IndicatorManager indicatorManager = db.IndicatorManagers.Where(i => i.personId == personId).FirstOrDefault();
        db.IndicatorManagers.Remove(indicatorManager);
        db.SaveChanges();
    }
    public bool authorizeTrainingAdmin(String LoginName)
    {
        //person=this.createPersonFromLogin(LoginName);
        bool auth;
        Person persn = this.getLoginPerson(LoginName);
        personId = db.People.Where(pp => pp.emailAddress.Equals(persn.emailAddress)).Select(p => p.personId).FirstOrDefault();
        SuperAdmin superAdmin = db.SuperAdmins.Where(s => s.personId == persn.personId).FirstOrDefault();
        TrainingAdmin ta = db.TrainingAdmins.Where(t => t.personId == persn.personId).FirstOrDefault();
        if (superAdmin != null || ta != null)
        {
            auth = true;
        }
        else
        {
            auth = false;
        }
        return auth;
    }
    public bool authorizeCourseAdmin(String LoginName, string actionType,Guid ? id)
    {
        bool authorised=new bool();
        Person persn = this.getLoginPerson(LoginName);
        personId = this.getPersonIdFromUserName(LoginName);
        SuperAdmin superAdmin = db.SuperAdmins.Where(s => s.personId == persn.personId).FirstOrDefault();
        TrainingAdmin ta = db.TrainingAdmins.Where(t => t.personId == persn.personId).FirstOrDefault();
        ManagementUnitAdmin mua = db.ManagementUnitAdmins.Where(m => m.personId == persn.personId).FirstOrDefault();
        if (superAdmin != null || ta != null)
        {
            return true;
        }else
        if (mua != null)
        {
            List<ManagingUnit> managingUnits = db.ManagementUnitAdmins.Where(mm => mm.personId==mua.personId).Select(mm => mm.ManagingUnits).ToList();
            if (actionType == "Index" || actionType == "Create")
            {
                authorised = true;
            }
            if (actionType == "Edit" || actionType == "Delete")
            {
                foreach (var item in managingUnits)
                {
                    List<Course> courses = db.Courses.Where(c => c.managingUnitId == item.managingUnitId && c.courseId == id).ToList();
                    foreach (var course in courses)
                    {
                        authorised = true;
                    }
                }
            }
            
        }
        else
        {
            authorised= false;
        }
        return authorised;

    }

        public bool authorizeDonor(String LoginName)
        {
            //person=this.createPersonFromLogin(LoginName);
            person = this.getLoginPerson(LoginName);
            personId = db.People.Where(pp => pp.emailAddress.Equals(person.emailAddress)).Select(p => p.personId).FirstOrDefault();
            bool super = this.checkSuperAdmin(person.personId);
            bool hq = this.checkHQAdmin(person.personId);
            bool country = this.checkCountryAdmin(person.personId);
            bool propAdmin = this.checkProposalManager(person.personId);
            if (super == true || hq == true || country == true || propAdmin == true)
            {
                return true;
            }else{
                return false;
            }


        }

        public bool authorizeCreateProp(String LoginName)
        {
            person = this.getLoginPerson(LoginName);
            SuperAdmin super = db.SuperAdmins.Where(s => s.personId == person.personId).FirstOrDefault();
            HQAdmin hq = db.HQAdmins.Where(h => h.personId == person.personId).FirstOrDefault();
            ProposalManager pm = db.ProposalManagers.Where(p => p.personId == person.personId).FirstOrDefault();
            CountryAdmin ca = db.CountryAdmins.Where(c => c.personId == person.personId).FirstOrDefault();
            if (super!=null ||hq!=null ||pm != null||ca!=null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
  
    }   

     
    }
