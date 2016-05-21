using Aims.Areas.ModReport.ViewModels;
using Aims.Models;
using Rotativa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;

namespace Aims.Areas.ModReport.Controllers
{
    public class ProgrammeReportController : AimsController
    {
        //
        // GET: /ModReport/ProgrammeReport/
        private AimsDataContext db = new AimsDataContext();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GeneralHpcReport()
        {
            ProgrammeReport pr = new ProgrammeReport();
            ViewBag.amrefOfficeId = new SelectList(pr.getAllAmrefOffices().OrderBy(o => o.amrefOfficeName), "Id", "amrefOfficeName");
            ViewBag.fincancialYearId = new SelectList(pr.allFinancialYears().OrderBy(f => f.financialYearName), "fincancialYearId", "financialYearName");
           
            return View(pr);
        }

        public ActionResult GeneralHpcReportPdf()
        {
            ProgrammeReport pr = new ProgrammeReport();
            ViewBag.amrefOfficeId = new SelectList(pr.getAllAmrefOffices().OrderBy(o => o.amrefOfficeName), "Id", "amrefOfficeName");
            ViewBag.fincancialYearId = new SelectList(pr.allFinancialYears().OrderBy(f => f.financialYearName), "fincancialYearId", "financialYearName");

            return new ViewAsPdf(pr);
        }

        [HttpPost]
        public ActionResult GeneralHpcReport( Guid amrefOfficeId, Guid fincancialYearId)
        {
            return RedirectToAction("Index", "CountryofficeProgrammeReport", new { financialYearId = fincancialYearId, officeId = amrefOfficeId });
        }


        public ActionResult GeneralHpcReportExcel(string exportTo)
        {
            //Response.AddHeader("Content-Type", "application/vnd.ms-excel");
            //Response.ContentType = "application/vnd.ms-excel";
            //Response.AddHeader("Content-Disposition", "attachment; filename=General Hpc Report.xls");
            //object to get the file type to download
            object exportToFile = new StringBuilder(exportTo.ToUpper()).ToString();

            //for excel format
            if (exportToFile.Equals("CSV"))
            {
                ViewBag.fileExtension = ".xls";
                ViewBag.contentType = "vnd.ms-excel";
            }
            //for word format
            else if (exportToFile.Equals("DOC"))
            {
                ViewBag.fileExtension = ".doc";
                ViewBag.contentType = "vnd.word";
            }

            //allow by default for word/excel no null allowed
            else
            {
                ViewBag.fileExtension = ".doc";
                ViewBag.contentType = "vnd.word";
            }
            string excelname = "General_Hpc_Report";
            ViewBag.filename = excelname;

            ProgrammeReport pr = new ProgrammeReport();
            ViewBag.amrefOfficeId = new SelectList(pr.getAllAmrefOffices().OrderBy(o => o.amrefOfficeName), "Id", "amrefOfficeName");
            ViewBag.fincancialYearId = new SelectList(pr.allFinancialYears().OrderBy(f => f.financialYearName), "fincancialYearId", "financialYearName");

            return View(pr);

        }

        //
        // GET: /ModReport/ProgrammeReport/Details/5
        public ActionResult projectsPerSdAndHsB(Guid strategicDirectionId, Guid healthSystemBlockId)
        {
            ProgrammeReport pr = new ProgrammeReport();
            pr.strategicDirection=db.StrategicDirections.Find(strategicDirectionId);
            pr.healthSystemBlock=db.HealthSystemBlocks.Find(healthSystemBlockId);
            
            return View(pr);
        }

        public ActionResult projectPerSD(Guid strategicDirectionId)
        {
            ProgrammeReport pr = new ProgrammeReport();
            pr.strategicDirection = db.StrategicDirections.Find(strategicDirectionId);
            return View(pr);
        }

        public ActionResult projectPerHSB(Guid healthSystemBlockId)
        {
            ProgrammeReport pr = new ProgrammeReport();
            pr.healthSystemBlock = db.HealthSystemBlocks.Find(healthSystemBlockId);

            return View(pr);
        }
        public ActionResult Details(int id)
        {
            return View();
        }

        public ActionResult CurrentOpenProjects(Guid financialYearId)
        {
            ProgrammeReport pr = new ProgrammeReport();
            pr.financialYear = db.FinancialYears.Find(financialYearId);

            return View(pr);
        }

        //download report for currentOpenProjects
        public ActionResult CurrentOpenProjectsPDF(Guid financialYearId)
        {
            ProgrammeReport pr = new ProgrammeReport();
            pr.financialYear = db.FinancialYears.Find(financialYearId);

            return new ViewAsPdf(pr);
        }

        //download excel and word for currentopenprojects
        public ActionResult CurrentOpenProjectsDownload(Guid financialYearId, String exportTo)
        {
            ProgrammeReport pr = new ProgrammeReport();
            pr.financialYear = db.FinancialYears.Find(financialYearId);

            object exportToFile = new StringBuilder(exportTo.ToUpper()).ToString();

            //for excel format
            if (exportToFile.Equals("CSV"))
            {
                ViewBag.fileExtension = ".xls";
                ViewBag.contentType = "vnd.ms-excel";
            }
            //for word format
            else if (exportToFile.Equals("DOC"))
            {
                ViewBag.fileExtension = ".doc";
                ViewBag.contentType = "vnd.word";
            }

            //allow by default for word no null allowed
            else
            {
                ViewBag.fileExtension = ".doc";
                ViewBag.contentType = "vnd.word";
            }
            string filename = "Open_Projects_in_" + pr.financialYear.financialYearName;
            ViewBag.filename = filename;

            return View(pr);
        }

          //
        // GET: /ModReport/ProgrammeReport/Create
        public ActionResult projectStartedInFinancialYear(Guid financialYearId)
        {
            ProgrammeReport pr = new ProgrammeReport();
            pr.financialYear = db.FinancialYears.Find(financialYearId);

            return View(pr);
        }

        //download report for projectStartedInFinancial
        public ActionResult projectStartedInFinancialYearPDF(Guid financialYearId)
        {
            ProgrammeReport pr = new ProgrammeReport();
            pr.financialYear = db.FinancialYears.Find(financialYearId);

            return new ViewAsPdf(pr);
        }

        //download excel and word for projectStartedInFinancial
        public ActionResult projectStartedInFinancialYearDownload(Guid financialYearId, String exportTo)
        {
            ProgrammeReport pr = new ProgrammeReport();
            pr.financialYear = db.FinancialYears.Find(financialYearId);

            object exportToFile = new StringBuilder(exportTo.ToUpper()).ToString();

            //for excel format
            if (exportToFile.Equals("CSV"))
            {
                ViewBag.fileExtension = ".xls";
                ViewBag.contentType = "vnd.ms-excel";
            }
            //for word format
            else if (exportToFile.Equals("DOC"))
            {
                ViewBag.fileExtension = ".doc";
                ViewBag.contentType = "vnd.word";
            }

            //allow by default for word no null allowed
            else
            {
                ViewBag.fileExtension = ".doc";
                ViewBag.contentType = "vnd.word";
            }
            string filename = "Open_Projects_in_" + pr.financialYear.financialYearName;
            ViewBag.filename = filename;

            return View(pr);
        }
        
        public ActionResult Create()
        {
            return View();
        }

        public ActionResult projectsEndedInFinancialYear(Guid financialYearId)
        {
            ProgrammeReport pr = new ProgrammeReport();
            pr.financialYear = db.FinancialYears.Find(financialYearId);

            return View(pr);
        }

        //download report for projectsEndedInFinancialYear
        public ActionResult projectsEndedInFinancialYearPDF(Guid financialYearId)
        {
            ProgrammeReport pr = new ProgrammeReport();
            pr.financialYear = db.FinancialYears.Find(financialYearId);

            return new ViewAsPdf(pr);
        }

        //download excel and word for projectsEndedInFinancialYear
        public ActionResult projectsEndedInFinancialYearDownload(Guid financialYearId, String exportTo)
        {
            ProgrammeReport pr = new ProgrammeReport();
            pr.financialYear = db.FinancialYears.Find(financialYearId);

            object exportToFile = new StringBuilder(exportTo.ToUpper()).ToString();

            //for excel format
            if (exportToFile.Equals("CSV"))
            {
                ViewBag.fileExtension = ".xls";
                ViewBag.contentType = "vnd.ms-excel";
            }
            //for word format
            else if (exportToFile.Equals("DOC"))
            {
                ViewBag.fileExtension = ".doc";
                ViewBag.contentType = "vnd.word";
            }

            //allow by default for word no null allowed
            else
            {
                ViewBag.fileExtension = ".doc";
                ViewBag.contentType = "vnd.word";
            }
            string filename = "Projects_Ended_in_" + pr.financialYear.financialYearName;
            ViewBag.filename = filename;

            return View(pr);
        }
        //
        // POST: /ModReport/ProgrammeReport/Create

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /ModReport/ProgrammeReport/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/ProgrammeReport/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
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
        // GET: /ModReport/ProgrammeReport/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/ProgrammeReport/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
