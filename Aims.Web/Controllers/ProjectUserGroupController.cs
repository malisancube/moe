namespace Aims.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Web.Mvc;
    using Areas.ModProject.Models;
    using Models;
    using ViewModel;

    public class ProjectUserGroupController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        private readonly UserManager usermanager = new UserManager();
        private ActivityLog al = new ActivityLog();
        private readonly ProjectSecurity projectSecurity = new ProjectSecurity();
        //
        // GET: /ProjectUserGroup/

        public ActionResult Index()
        {
            var loginName = HttpContext.User.Identity.Name;
            var countryAdmin = new CountryAdmin();
            var sa = new SuperAdmin();
            var ha = new HQAdmin();

            var person = new Person();
            person = projectSecurity.getPersonfromLoginName(loginName);
            countryAdmin = db.CountryAdmins.Where(c => c.personId.Equals(person.personId)).FirstOrDefault();
            sa = db.SuperAdmins.Where(s => s.personId.Equals(person.personId)).FirstOrDefault();
            ha = db.HQAdmins.Where(h => h.personId.Equals(person.personId)).FirstOrDefault();
            var projectAdmin = new List<Project>();
            projectAdmin = db.Projects.Where(pp => pp.personId.Equals(person.personId)).ToList();


            if (sa != null || ha != null)
            {
                var requests = db.ProjectUserGroups.ToList().OrderBy(p => p.emailAddress);
                // var userGrp=db
                ViewBag.approved = requests.Where(r => r.approved).Count();
                ViewBag.notApproved = requests.Where(r => r.approved == false).Count();
                return View(requests);
            }
            if (countryAdmin != null)
            {
                var projects =
                    (from pi in db.ProjectImplementingOffices
                        where pi.amrefOfficeId == countryAdmin.amrefOfficeId
                        select pi.Projects).ToList();
                var requests = new List<ProjectUserGroup>();
                foreach (var item in projects)
                {
                    var pug = new List<ProjectUserGroup>();
                    pug = db.ProjectUserGroups.Where(r => r.projectId == item.Id).ToList();
                    requests.AddRange(pug);
                    ViewBag.approved = requests.Where(r => r.approved).Count();
                    ViewBag.notApproved = requests.Where(r => r.approved == false).Count();
                }
                return View(requests);
            }
            if (projectAdmin != null)
            {
                var requests = db.ProjectUserGroups.Where(p => p.Projects.personId == person.personId).ToList();
                ViewBag.approved = requests.Where(r => r.approved).Count();
                ViewBag.notApproved = requests.Where(r => r.approved == false).Count();
                return View(requests);
            }

            if (sa == null && ha == null && countryAdmin == null && projectAdmin.Count() <= 0)
            {
                // var 
                TempData["UnAuthorised"] = "You must be a project manager to access this module";
            }
            return View();
        }

        public ActionResult ApproveRequest(Guid projectUserGroupId)
        {
            var pug = db.ProjectUserGroups.Find(projectUserGroupId);
            var person = db.People.Where(p => p.emailAddress == pug.emailAddress).FirstOrDefault();
            pug.approved = true;
            db.Entry(pug).State = EntityState.Modified;
            db.SaveChanges();
            if (usermanager.checkGuest(person.personId) == true)
            {
                usermanager.deleteFromGuest(person.personId);
            }
            return RedirectToAction("Index");
        }

        public ActionResult Revoke(Guid projectUserGroupId)
        {
            var pug = db.ProjectUserGroups.Find(projectUserGroupId);
            pug.approved = false;
            db.Entry(pug).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        //
        // GET: /ProjectUserGroup/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ProjectUserGroup/Create

        public ActionResult Create()
        {
            var logInName = User.Identity.Name;
            var emailAddress = db.People.Find(usermanager.getPersonIdFromUserName(logInName)).emailAddress;
            var person = db.People.Where(p => p.emailAddress == emailAddress).FirstOrDefault();
            ViewBag.fullName = person.FullName;
            ViewBag.emailAddress = emailAddress;
            ViewBag.userGroupId = new SelectList(db.UserGroup.OrderBy(p => p.groupName), "userGroupId", "groupName");
            //  ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.Where(c => c.amrefOfficeStatus == true).OrderBy(a=>a.amrefOfficeName), "amrefOfficeId", "amrefOfficeName");
            ViewBag.amrefOfficeId =
                new SelectList(
                    db.ProjectImplementingOffices.Select(p => p.AmrefOffices)
                        .Where(a => a.amrefOfficeStatus)
                        .OrderBy(a => a.amrefOfficeName)
                        .Distinct(), "amrefOfficeId", "amrefOfficeName");

            return View();
        }

        public JsonResult GetProjectsByCountry(Guid amrefOfficeId)
        {
            var projects =
                (from pi in db.ProjectImplementingOffices where pi.amrefOfficeId == amrefOfficeId select pi.Projects)
                    .ToList();
            var projectData =
                projects.Select(p => new SelectListItem {Text = p.projectLongTitle.ToString(), Value = p.Id.ToString()});
            return Json(projectData, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAmrefOffices()
        {
            var offices = db.AmrefOffices.ToList();
            var officeData =
                offices.Select(
                    office =>
                        new SelectListItem
                        {
                            Text = office.amrefOfficeName.ToString(),
                            Value = office.amrefOfficeId.ToString()
                        });
            return Json(officeData, JsonRequestBehavior.AllowGet);
        }

        //
        // POST: /ProjectUserGroup/Create

        [HttpPost]
        public ActionResult Create(string emailAddress, Guid userGroupId, List<Guid> projectId)
        {
            if (ModelState.IsValid)
            {
                if (projectId == null)
                {
                    TempData["FailMessage"] = "Please Select at least one project";
                    return RedirectToAction("Create");
                }
                if (userGroupId == Guid.Parse("606B9DA7-F3CE-458F-A929-F22036D921D7"))
                {
                    TempData["FailMessage"] = "You cannot request Guest Role for project admin rights";
                    return RedirectToAction("Create");
                }
                foreach (var item in projectId)
                {
                    var requestMade =
                        db.ProjectUserGroups.Where(pu => pu.emailAddress == emailAddress && pu.projectId == item)
                            .Select(pu => pu)
                            .FirstOrDefault();
                    var groupRoleId =
                        db.GroupRoles.Where(gr => gr.userGroupId == userGroupId)
                            .Select(gr => gr.groupRoleId)
                            .FirstOrDefault();
                    var mailToAddress = db.Projects.Find(item).managerEmail;
                    if (requestMade != null)
                    {
                        TempData["RequestMade"] = "You have already made a user access request to this project [" +
                                                  requestMade.Projects.projectLongTitle + "]";
                        return RedirectToAction("Create");
                    }
                    var pug = new ProjectUserGroup();
                    pug.projectUserGroupId = Guid.NewGuid();
                    pug.emailAddress = emailAddress;
                    pug.groupRoleId = groupRoleId;
                    pug.projectId = item;
                    db.ProjectUserGroups.Add(pug);
                    db.SaveChanges();
                    //MailMessage mail = new MailMessage();
                    //mail.To.Add(mailToAddress);
                    TempData["SuccessMessage"] =
                        "Project Requests Made. Kindly wait for email notifications from the respective Project Admins";
                    return RedirectToAction("Create");
                }
            }
            ViewBag.emailAddress = emailAddress;
            ViewBag.userGroupId = new SelectList(db.UserGroup, "userGroupId", "groupName");
            ViewBag.amrefOfficeId = new SelectList(db.AmrefOffices.Where(c => c.amrefOfficeStatus), "amrefOfficeId",
                "amrefOfficeName");
            return View();
        }

        [HttpPost]
        public ActionResult RequestFromProjectProfile(Guid projectId, string emailAddress, Guid userGroupId)
        {
            var requestMade =
                db.ProjectUserGroups.Where(pu => pu.emailAddress == emailAddress && pu.projectId == projectId)
                    .Select(pu => pu)
                    .FirstOrDefault();
            var groupRoleId =
                db.GroupRoles.Where(gr => gr.userGroupId == userGroupId).Select(gr => gr.groupRoleId).FirstOrDefault();
            var mailToAddress = db.Projects.Find(projectId).managerEmail;
            if (requestMade != null)
            {
                TempData["RequestMade"] = "You have already made a user access request to this project [" +
                                          requestMade.Projects.projectLongTitle + "]";
                return RedirectToAction("Edit", "ProjectDetail", new {projectId});
            }
            var pug = new ProjectUserGroup();
            pug.projectUserGroupId = Guid.NewGuid();
            pug.emailAddress = emailAddress;
            pug.groupRoleId = groupRoleId;
            pug.projectId = projectId;
            db.ProjectUserGroups.Add(pug);
            db.SaveChanges();
            //MailMessage mail = new MailMessage();
            //mail.To.Add(mailToAddress);
            TempData["RequestSuccessful"] =
                "Project Requests Made. Kindly wait for email notifications from the respective Project Admin";
            return RedirectToAction("Edit", "ProjectDetail", new {projectId});
        }

        //
        // GET: /ProjectUserGroup/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /ProjectUserGroup/Edit/5

        [HttpPost]
        public ActionResult Edit(Guid id)
        {
            var pug = db.ProjectUserGroups.Find(id);
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /ProjectUserGroup/Delete/5

        public ActionResult Delete(Guid id)
        {
            var pug = db.ProjectUserGroups.Find(id);
            return View(pug);
        }

        //
        // POST: /ProjectUserGroup/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            var pug = db.ProjectUserGroups.Find(id);
            db.ProjectUserGroups.Remove(pug);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}