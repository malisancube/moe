using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModProposal.Models;
using Aims.Models;
using System.IO;
using System.Reflection;
using System.Security.AccessControl;
using System.Security.Principal;

namespace Aims.Areas.ModProposal.Controllers
{ 
    public class ProposalSubmissionController : AimsController
    {
        private AimsDataContext db = new AimsDataContext();
        private ActivityLog al = new ActivityLog();
        //
        // GET: /ModProposal/ProposalSubmission/

        public ViewResult Index()
        {
            var proposalsubmissions = db.ProposalSubmissions.Include(p => p.ProposalSubmissionTypes).Include(p => p.Proposals);
            return View(proposalsubmissions.ToList());
        }

        //
        // GET: /ModProposal/ProposalSubmission/Details/5

        public ViewResult Details(Guid id)
        {
          
            ProposalSubmission proposalsubmission = db.ProposalSubmissions.Find(id);
            return View(proposalsubmission);
        }

        //
        // GET: /ModProposal/ProposalSubmission/Create

        public ActionResult Create(Guid proposalId)
        {
            Proposal proposal = db.Proposals.Find(proposalId);
            ViewBag.proposalSubmissionTypeId = new SelectList(db.ProposalSubmissionTypes, "proposalSubmissionTypeId", "submissionTypeName");
            ViewBag.proposalId = proposalId;
            
            return View();
        } 

        //
        // POST: /ModProposal/ProposalSubmission/Create

        [HttpPost]
        public ActionResult Create(ProposalSubmission proposalsubmission, HttpPostedFileBase docfilename)
        {
            if (ModelState.IsValid)
            {
                proposalsubmission.proposalSubmissionId = Guid.NewGuid();
                proposalsubmission.docfilename = docfilename.FileName.ToString();

               if (docfilename.ContentLength > 0)
                {
                    char DirSeparator = Path.DirectorySeparatorChar;
                    string filePath = Path.Combine(Server.MapPath("~\\App_Data" + DirSeparator + "uploads" + DirSeparator), Path.GetFileName(docfilename.FileName));
                   
                    if (!Directory.Exists(filePath))
                    {
                        Directory.CreateDirectory(filePath);
                    }
                    docfilename.SaveAs(filePath);
                }

              //  proposalsubmission.docfilename = file.FileName;
              
                db.ProposalSubmissions.Add(proposalsubmission);
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsubmission.proposalSubmissionId);
                ViewBag.docUrl = docfilename.FileName;
                return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId=proposalsubmission.proposalId});  
            }

            ViewBag.proposalSubmissionTypeId = new SelectList(db.ProposalSubmissionTypes, "proposalSubmissionTypeId", "submissionTypeName", proposalsubmission.proposalSubmissionTypeId);
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalsubmission.proposalId);
            return View(proposalsubmission);
        }

        public FileResult DownLoad(Guid id,string fileName)
        {
            var path = "~/App_Data/uploads/proposals/" + id.ToString() + "-" + fileName;
            FileInfo fileInfo = new FileInfo(path);
            string contentType = GetMimeType(fileName);
            return File(path, contentType, fileName);
        }

        public static string GetMimeType(string fileName)
        {
            string mimeType = "application/unknown";
            string ext = Path.GetExtension(fileName).ToLower();
            Microsoft.Win32.RegistryKey regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(ext); // henter info fra windows registry
            if (regKey != null && regKey.GetValue("Content Type") != null)
            {
                mimeType = regKey.GetValue("Content Type").ToString();
            }
            else if (ext == ".pdf")
            {
                mimeType = "application/pdf";
            }
            else if (ext == ".doc" || ext == ".docx")
            {
                mimeType = "application/word";
            }
            else if (ext == ".xls" || ext == ".xlsx")
            {
                mimeType = "application/excel";
            }
            else if (ext == ".ppt" || ext == ".pptx")
            {
                mimeType = "application/powerpoint";
            }
            else if (ext == ".png")
            {
                mimeType = "image/png";
            }
            else if (ext == ".jpg")
            {
                mimeType = "image/jpg";
            }
            else if (ext == ".gif")
            {
                mimeType = "image/gif";
            }
            else if (ext == ".tiff")
            {
                mimeType = "image/tiff";
            }
            return mimeType;
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult UploadFile(ProposalSubmission proposalsubmission, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                proposalsubmission.proposalSubmissionId = Guid.NewGuid();

                // Verify that the user selected a file
                if (file != null && file.ContentLength > 0)
                {
                    // extract only the fielname
                    var fileName = Path.GetFileName(file.FileName);
                    proposalsubmission.docfilename = fileName;
                    // store the file inside ~/App_Data/uploads folder
                    DirectorySecurity dacl = new DirectorySecurity();


                    dacl.AddAccessRule(new FileSystemAccessRule("everyone", FileSystemRights.CreateFiles,
                                                            InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit,
                                                            PropagationFlags.NoPropagateInherit, AccessControlType.Allow));
                    var dir = Directory.CreateDirectory("~/App_Data/uploads/" + proposalsubmission.proposalSubmissionId);
                    dir.SetAccessControl(dacl);
                        var path = Path.Combine(Server.MapPath(dir.ToString()), fileName);
                        file.SaveAs(path);
                    
                    
                }
                db.ProposalSubmissions.Add(proposalsubmission);
                db.SaveChanges();

                al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsubmission.proposalSubmissionId);
                return RedirectToAction("Edit", "ProposalDetail", new { proposalId = proposalsubmission.proposalId }); 
            }

            ViewBag.proposalSubmissionTypeId = new SelectList(db.ProposalSubmissionTypes, "proposalSubmissionTypeId", "submissionTypeName", proposalsubmission.proposalSubmissionTypeId);
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalsubmission.proposalId);
            return View(proposalsubmission);
        }
        public ActionResult Upload(ProposalSubmission proposalsubmission, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                proposalsubmission.proposalSubmissionId = Guid.NewGuid();

                // Verify that the user selected a file
                if (file != null && file.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(file.FileName);
                    proposalsubmission.docfilename = fileName;
                    var path = Path.Combine(Server.MapPath("~/App_Data/uploads/proposals/"), proposalsubmission.proposalSubmissionId.ToString()+"-"+fileName);
                    file.SaveAs(path);

                }
                db.ProposalSubmissions.Add(proposalsubmission);
                db.SaveChanges();

                al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsubmission.proposalSubmissionId);
                return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalsubmission.proposalId });
            }

            ViewBag.proposalSubmissionTypeId = new SelectList(db.ProposalSubmissionTypes, "proposalSubmissionTypeId", "submissionTypeName", proposalsubmission.proposalSubmissionTypeId);
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalsubmission.proposalId);
            return View(proposalsubmission);
        }
        private bool GrantAccess(string fullPath)
        {
            DirectoryInfo dInfo = new DirectoryInfo(fullPath);
            DirectorySecurity dSecurity = dInfo.GetAccessControl();
            dSecurity.AddAccessRule(new FileSystemAccessRule("everyone", FileSystemRights.FullControl,
                                                             InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit,
                                                             PropagationFlags.NoPropagateInherit, AccessControlType.Allow));
            dInfo.SetAccessControl(dSecurity);
            return true;
        }
        public JsonResult GetSubmissionTypes()
        {
            var proposalSubmissionTypeList = db.ProposalSubmissionTypes.ToList();
            var proposalSubmissionTypeData = proposalSubmissionTypeList.Select(pst => new SelectListItem { Text = pst.submissionTypeName.ToString(), Value = pst.proposalSubmissionTypeId.ToString() });
            return Json(proposalSubmissionTypeData, JsonRequestBehavior.AllowGet);
        }
        //
        // GET: /ModProposal/ProposalSubmission/Edit/5
 
        public ActionResult Edit(Guid id)
        {
            ProposalSubmission proposalsubmission = db.ProposalSubmissions.Find(id);
            ViewBag.proposalSubmissionTypeId = new SelectList(db.ProposalSubmissionTypes, "proposalSubmissionTypeId", "submissionTypeName", proposalsubmission.proposalSubmissionTypeId);
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalsubmission.proposalId);
            return View(proposalsubmission);
        }

        //
        // POST: /ModProposal/ProposalSubmission/Edit/5

        [HttpPost]
        public ActionResult Edit(ProposalSubmission proposalsubmission)
        {
            if (ModelState.IsValid)
            {
                db.Entry(proposalsubmission).State = EntityState.Modified;
                db.SaveChanges();
                al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsubmission.proposalSubmissionId);
                return RedirectToAction("Edit", "ProposalDetail", new { proposalId = proposalsubmission.proposalId }); 
            }
            ViewBag.proposalSubmissionTypeId = new SelectList(db.ProposalSubmissionTypes, "proposalSubmissionTypeId", "submissionTypeName", proposalsubmission.proposalSubmissionTypeId);
            ViewBag.proposalId = new SelectList(db.Proposals, "proposalId", "proposalTitle", proposalsubmission.proposalId);
            return View(proposalsubmission);
        }

        //
        // GET: /ModProposal/ProposalSubmission/Delete/5
 
        public ActionResult Delete(Guid id)
        {
            ProposalSubmission proposalsubmission = db.ProposalSubmissions.Find(id);
            return View(proposalsubmission);
        }

        //
        // POST: /ModProposal/ProposalSubmission/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {            
            ProposalSubmission proposalsubmission = db.ProposalSubmissions.Find(id);
            db.ProposalSubmissions.Remove(proposalsubmission);
            db.SaveChanges();
            al.saveActivityLog(this.GetType().Name.ToString(), HttpContext.User.Identity.Name.ToString(), MethodBase.GetCurrentMethod().Name.ToString(), proposalsubmission.proposalSubmissionId);
            return RedirectToAction("EditProposalDetail", "Proposal", new { proposalId = proposalsubmission.proposalId }); 
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}