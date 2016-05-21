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
    public class FyProgrammeReportController : AimsController
    {
        //
        // GET: /ModReport/FyProgrammeReport/
        private AimsDataContext db = new AimsDataContext();

        public ActionResult GeneralHpcReport(Guid financialYearId)
        {
            FyProgrammeReport pr = new FyProgrammeReport();

            pr.financialYear = db.FinancialYears.Find(financialYearId);
            ViewBag.amrefOfficeId = new SelectList(pr.getAllAmrefOffices().OrderBy(o=>o.amrefOfficeName), "Id", "amrefOfficeName");
            ViewBag.fincancialYearId = new SelectList(pr.allFinancialYears().OrderBy(f => f.financialYearName), "fincancialYearId", "financialYearName");
            return View(pr);
        }

        public ActionResult GeneralHpcReportPdf(Guid financialYearId)
        {
            FyProgrammeReport pr = new FyProgrammeReport();

            pr.financialYear = db.FinancialYears.Find(financialYearId);
            ViewBag.amrefOfficeId = new SelectList(pr.getAllAmrefOffices().OrderBy(o => o.amrefOfficeName), "Id", "amrefOfficeName");
            ViewBag.fincancialYearId = new SelectList(pr.allFinancialYears().OrderBy(f => f.financialYearName), "fincancialYearId", "financialYearName");
            return new ViewAsPdf(pr);
        }

        [HttpPost]
        public ActionResult GeneralHpcReport(Guid financialYearId, Guid amrefOfficeId)
        {
            return RedirectToAction("Index", "CountryofficeProgrammeReport", new { financialYearId = financialYearId,officeId=amrefOfficeId });
        }


        public ActionResult GeneralHpcReportExcel(Guid financialYearId, String exportTo)
        {
           

            FyProgrammeReport pr = new FyProgrammeReport();

            pr.financialYear = db.FinancialYears.Find(financialYearId);
            ViewBag.amrefOfficeId = new SelectList(pr.getAllAmrefOffices().OrderBy(o => o.amrefOfficeName), "Id", "amrefOfficeName");
            ViewBag.fincancialYearId = new SelectList(pr.allFinancialYears().OrderBy(f => f.financialYearName), "fincancialYearId", "financialYearName");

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
            string excelname = "General_HPC_Report_for_" + pr.financialYear.financialYearName + "_FY";
            ViewBag.filename = excelname;
            //Response.AddHeader("Content-Type", "application/vnd.ms-excel");
            //Response.ContentType = "application/vnd.ms-excel";
            //Response.AddHeader("Content-Disposition", " attachment; filename="+excelname+".xls");

            return View(pr);
        }


        public ActionResult projectsPerSdAndHsB(Guid strategicDirectionId, Guid healthSystemBlockId, Guid financialyearId)
        {
            FyProgrammeReport fypr = new FyProgrammeReport();
            fypr.financialYear = db.FinancialYears.Find(financialyearId);
            fypr.strategicDirection = db.StrategicDirections.Find(strategicDirectionId);
            fypr.healthSystemBlock = db.HealthSystemBlocks.Find(healthSystemBlockId);

            return View(fypr);
        }

        //download report for projectPerSD in pdf
        public ActionResult projectsPerSdAndHsBPDF(Guid strategicDirectionId, Guid healthSystemBlockId, Guid financialyearId)
        {
            FyProgrammeReport fypr = new FyProgrammeReport();
            fypr.financialYear = db.FinancialYears.Find(financialyearId);
            fypr.strategicDirection = db.StrategicDirections.Find(strategicDirectionId);
            fypr.healthSystemBlock = db.HealthSystemBlocks.Find(healthSystemBlockId);

            return new ViewAsPdf(fypr);
        }

        //download excel and word for projectPerSD
        public ActionResult projectsPerSdAndHsBDownload(Guid strategicDirectionId, Guid healthSystemBlockId, Guid financialyearId, String exportTo)
        {
            FyProgrammeReport fypr = new FyProgrammeReport();
            fypr.financialYear = db.FinancialYears.Find(financialyearId);
            fypr.strategicDirection = db.StrategicDirections.Find(strategicDirectionId);
            fypr.healthSystemBlock = db.HealthSystemBlocks.Find(healthSystemBlockId);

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
            string filename = "Project_Under_SD_HSB_" + fypr.financialYear.financialYearName + "_FY";
            ViewBag.filename = filename;

            return View(fypr);
        }

        public ActionResult projectPerSD(Guid strategicDirectionId, Guid financialyearId)
        {
            FyProgrammeReport pr = new FyProgrammeReport();

            pr.financialYear = db.FinancialYears.Find(financialyearId);
            pr.strategicDirection = db.StrategicDirections.Find(strategicDirectionId);
            return View(pr);
        }

        //download report for projectPerSD in pdf
        public ActionResult projectPerSDPDF(Guid strategicDirectionId, Guid financialyearId)
        {
            FyProgrammeReport pr = new FyProgrammeReport();

            pr.financialYear = db.FinancialYears.Find(financialyearId);
            pr.strategicDirection = db.StrategicDirections.Find(strategicDirectionId);

            return new ViewAsPdf(pr);
        }

        //download excel and word for projectPerSD
        public ActionResult projectPerSDDownload(Guid strategicDirectionId, Guid financialyearId, String exportTo)
        {
            FyProgrammeReport pr = new FyProgrammeReport();

            pr.financialYear = db.FinancialYears.Find(financialyearId);
            pr.strategicDirection = db.StrategicDirections.Find(strategicDirectionId);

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
            string filename = "Project_per_SD_" + pr.financialYear.financialYearName + "_FY";
            ViewBag.filename = filename;

            return View(pr);
        }

        public ActionResult projectPerHSB(Guid healthSystemBlockId, Guid financialyearId)
        {
            FyProgrammeReport fypr = new FyProgrammeReport();
            fypr.financialYear = db.FinancialYears.Find(financialyearId);
            fypr.healthSystemBlock = db.HealthSystemBlocks.Find(healthSystemBlockId);

            return View(fypr);
        }

        //download report for projectPerHSB in pdf
        public ActionResult projectPerHSBPDF(Guid healthSystemBlockId, Guid financialyearId)
        {
            FyProgrammeReport fypr = new FyProgrammeReport();
            fypr.financialYear = db.FinancialYears.Find(financialyearId);
            fypr.healthSystemBlock = db.HealthSystemBlocks.Find(healthSystemBlockId);

            return new ViewAsPdf(fypr);
        }

        //download excel and word for projectPerHSB
        public ActionResult projectPerHSBDownload(Guid healthSystemBlockId, Guid financialyearId, String exportTo)
        {
            FyProgrammeReport fypr = new FyProgrammeReport();
            fypr.financialYear = db.FinancialYears.Find(financialyearId);
            fypr.healthSystemBlock = db.HealthSystemBlocks.Find(healthSystemBlockId);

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
            string filename = "Project_in_" + fypr.financialYear.financialYearName + "_FY";
            ViewBag.filename = filename;

            return View(fypr);
        }

        public ActionResult CurrentOpenProjects(Guid financialYearId, Guid financialyearId)
        {
            ProgrammeReport pr = new ProgrammeReport();
            pr.financialYear = db.FinancialYears.Find(financialyearId);
            pr.financialYear = db.FinancialYears.Find(financialYearId);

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

        public ActionResult projectsEndedInFinancialYear(Guid financialYearId)
        {
            ProgrammeReport pr = new ProgrammeReport();
            pr.financialYear = db.FinancialYears.Find(financialYearId);

            return View(pr);
        }
       










        public ActionResult Index()
        {
            return View();
        }

        //
        // GET: /ModReport/FyProgrammeReport/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModReport/FyProgrammeReport/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModReport/FyProgrammeReport/Create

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
        // GET: /ModReport/FyProgrammeReport/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/FyProgrammeReport/Edit/5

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
        // GET: /ModReport/FyProgrammeReport/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/FyProgrammeReport/Delete/5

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
