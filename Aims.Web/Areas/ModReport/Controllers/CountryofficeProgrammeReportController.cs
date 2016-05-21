using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using Aims.Areas.ModReport.ViewModels;
using Aims.Models;
using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModBusinessPlan.Models;
using System.Text;
using Rotativa;
namespace Aims.Areas.ModReport.Controllers
{
    public class CountryofficeProgrammeReportController : AimsController
    {
        //
        // GET: /ModReport/CountryProgrammeReport/
        AimsDataContext db = new AimsDataContext();

        public ActionResult Index(Guid financialYearId, Guid officeId)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.amrefOffice = new AmrefOffice(); 
            cpr.amrefOffice=db.AmrefOffices.Find(officeId);
            cpr.financialYear = new FinancialYear();
            cpr.financialYear = db.FinancialYears.Find(financialYearId);
            ViewBag.amrefOfficeId = new SelectList(cpr.getAllAmrefOffices().OrderBy(o => o.amrefOfficeName), "Id", "amrefOfficeName");
            return View(cpr);
        }

        //Download as pdf report for index
        public ActionResult CountryofficeProgrammeReportPdf(Guid financialYearId, Guid officeId)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.amrefOffice = new AmrefOffice();
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            cpr.financialYear = new FinancialYear();
            cpr.financialYear = db.FinancialYears.Find(financialYearId);
            ViewBag.amrefOfficeId = new SelectList(cpr.getAllAmrefOffices().OrderBy(o => o.amrefOfficeName), "Id", "amrefOfficeName");
            return new ViewAsPdf(cpr);
        }

        //Download for excel and word for index
        public ActionResult CountryofficeProgrammeReportDownload(Guid financialYearId, Guid officeId, String exportTo)
        {


            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.amrefOffice = new AmrefOffice();
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            cpr.financialYear = new FinancialYear();
            cpr.financialYear = db.FinancialYears.Find(financialYearId);
            ViewBag.amrefOfficeId = new SelectList(cpr.getAllAmrefOffices().OrderBy(o => o.amrefOfficeName), "Id", "amrefOfficeName");
            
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
            string excelname = "Country_office_Hpc_Report_" + cpr.financialYear.financialYearName + "_FY";
            ViewBag.filename = excelname;
            //Response.AddHeader("Content-Type", "application/vnd.ms-excel");
            //Response.ContentType = "application/vnd.ms-excel";
            //Response.AddHeader("Content-Disposition", " attachment; filename="+excelname+".xls");

            return View(cpr);
        }

        [HttpPost]
        public ActionResult ChangeCountry(Guid amrefOfficeId, Guid fincancialYearId)
        {
            return RedirectToAction("Index", "CountryofficeProgrammeReport", new { financialYearId = fincancialYearId, officeId = amrefOfficeId });
        }

        [HttpPost]
        public ActionResult ChangeCountryData(Guid amrefOfficeId, Guid fincancialYearId)
        {
            return RedirectToAction("DataCompliance", "CountryofficeProgrammeReport", new { financialYearId = fincancialYearId, officeId = amrefOfficeId });
        }

        public ActionResult DataCompliance(Guid financialYearId, Guid officeId)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();

            cpr.amrefOffice = new AmrefOffice();
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            cpr.financialYear = new FinancialYear();
            cpr.financialYear = db.FinancialYears.Find(financialYearId);
            ViewBag.amrefOfficeId = new SelectList(cpr.getAllAmrefOffices().OrderBy(o => o.amrefOfficeName), "Id", "amrefOfficeName");


            cpr.financialYear = db.FinancialYears.Find(financialYearId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            return View(cpr);
        }


        public ActionResult IndexExcel(Guid financialYearId, Guid officeId)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.amrefOffice = new AmrefOffice();
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            cpr.financialYear = new FinancialYear();
            cpr.financialYear = db.FinancialYears.Find(financialYearId);
            ViewBag.amrefOfficeId = new SelectList(cpr.getAllAmrefOffices().OrderBy(o => o.amrefOfficeName), "Id", "amrefOfficeName");
            string excelname = "Country HPC Report for " + cpr.amrefOffice.amrefOfficeName + " for " + cpr.financialYear.financialYearName + " FY";
            //Response.AddHeader("Content-Type", "application/vnd.ms-excel");
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", " attachment; filename="+excelname+".xls");


            return View(cpr);
        }

        public ActionResult projectsPerSdAndHsB(Guid strategicDirectionId, Guid healthSystemBlockId, Guid financialyearId, Guid officeId)
        {
            
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            cpr.financialYear = db.FinancialYears.Find(financialyearId);
            cpr.strategicDirection = db.StrategicDirections.Find(strategicDirectionId);
            cpr.healthSystemBlock = db.HealthSystemBlocks.Find(healthSystemBlockId);

            return View(cpr);
        }

        //Download as pdf report for projectsPerSdAndHsB
        public ActionResult projectsPerSdAndHsBPdf(Guid strategicDirectionId, Guid healthSystemBlockId, Guid financialyearId, Guid officeId)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            cpr.financialYear = db.FinancialYears.Find(financialyearId);
            cpr.strategicDirection = db.StrategicDirections.Find(strategicDirectionId);
            cpr.healthSystemBlock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            return new ViewAsPdf(cpr);
        }

        //Download for excel and word for projectsPerSdAndHsB
        public ActionResult projectsPerSdAndHsBDownload(Guid strategicDirectionId, Guid healthSystemBlockId, Guid financialyearId, Guid officeId, String exportTo)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            cpr.financialYear = db.FinancialYears.Find(financialyearId);
            cpr.strategicDirection = db.StrategicDirections.Find(strategicDirectionId);
            cpr.healthSystemBlock = db.HealthSystemBlocks.Find(healthSystemBlockId);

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
            string excelname = "Projects_In_" + cpr.financialYear.financialYearName + "_FY";
            ViewBag.filename = excelname;

            return View(cpr);
        }

        public ActionResult projectPerSD(Guid strategicDirectionId, Guid financialyearId, Guid officeId)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();

            cpr.financialYear = db.FinancialYears.Find(financialyearId);
            cpr.strategicDirection = db.StrategicDirections.Find(strategicDirectionId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            return View(cpr);
        }

        //Download as pdf report for projectPerSD
        public ActionResult projectPerSDPdf(Guid strategicDirectionId, Guid financialyearId, Guid officeId)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();

            cpr.financialYear = db.FinancialYears.Find(financialyearId);
            cpr.strategicDirection = db.StrategicDirections.Find(strategicDirectionId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            return new ViewAsPdf(cpr);
        }

        //Download for excel and word for projectPerSD
        public ActionResult projectPerSDDownload(Guid strategicDirectionId, Guid financialyearId, Guid officeId, String exportTo)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();

            cpr.financialYear = db.FinancialYears.Find(financialyearId);
            cpr.strategicDirection = db.StrategicDirections.Find(strategicDirectionId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);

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
            string excelname = "Projects_In_" + cpr.financialYear.financialYearName + "_FY";
            ViewBag.filename = excelname;

            return View(cpr);
        }

        public ActionResult projectPerHSB(Guid healthSystemBlockId, Guid financialyearId, Guid officeId)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.financialYear = db.FinancialYears.Find(financialyearId);
            cpr.healthSystemBlock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            return View(cpr);
        }

        //Download as pdf report for projectPerHSB
        public ActionResult projectPerHSBPdf(Guid healthSystemBlockId, Guid financialyearId, Guid officeId)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.financialYear = db.FinancialYears.Find(financialyearId);
            cpr.healthSystemBlock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            return new ViewAsPdf(cpr);
        }

        //Download for excel and word for projectPerHSB
        public ActionResult projectPerHSBDownload(Guid healthSystemBlockId, Guid financialyearId, Guid officeId, String exportTo)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.financialYear = db.FinancialYears.Find(financialyearId);
            cpr.healthSystemBlock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);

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
            string excelname = "Projects_In_" + cpr.financialYear.financialYearName + "_FY";
            ViewBag.filename = excelname;

            return View(cpr);
        }

        public ActionResult CurrentOpenProjects(Guid financialYearId, Guid financialyearId, Guid officeId)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.financialYear = db.FinancialYears.Find(financialYearId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            return View(cpr);
        }

        //download as PDF
        public ActionResult CurrentOpenProjectsPDF(Guid financialYearId, Guid financialyearId, Guid officeId)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.financialYear = db.FinancialYears.Find(financialYearId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            return new ViewAsPdf(cpr);
        }

        //downlooad to excel and word
        public ActionResult CurrentOpenProjectsDownload(Guid financialYearId, Guid financialyearId, Guid officeId, String exportTo)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.financialYear = db.FinancialYears.Find(financialYearId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            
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
            string filename = "Open_Projects_in_"+ cpr.amrefOffice.amrefOfficeName +"_FY_"+cpr.financialYear.financialYearName;
            ViewBag.filename = filename;
            
            return View(cpr);
        }
        //
        // GET: /ModReport/ProgrammeReport/Create
        public ActionResult projectStartedInFinancialYear(Guid financialYearId, Guid officeId)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.financialYear = db.FinancialYears.Find(financialYearId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            return View(cpr);
        }

        //Download as pdf report for projectStartedInFinancialYear
        public ActionResult projectStartedInFinancialYearPdf(Guid financialYearId, Guid officeId)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.financialYear = db.FinancialYears.Find(financialYearId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            return new ViewAsPdf(cpr);
        }

        //Download for excel and word for projectStartedInFinancialYear
        public ActionResult projectStartedInFinancialYearDownload(Guid financialYearId, Guid officeId, String exportTo)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.financialYear = db.FinancialYears.Find(financialYearId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);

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
            string excelname = "Projects_Started_In_" + cpr.financialYear.financialYearName + "_FY";
            ViewBag.filename = excelname;

            return View(cpr);
        }

        public ActionResult projectsEndedInFinancialYear(Guid financialYearId, Guid officeId)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.financialYear = db.FinancialYears.Find(financialYearId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            return View(cpr);
        }

        //Download as pdf report for projectsEndedInFinancialYear
        public ActionResult projectsEndedInFinancialYearPdf(Guid financialYearId, Guid officeId)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.financialYear = db.FinancialYears.Find(financialYearId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);
            return new ViewAsPdf(cpr);
        }

        //Download for excel and word for projectsEndedInFinancialYear
        public ActionResult projectsEndedInFinancialYearDownload(Guid financialYearId, Guid officeId, String exportTo)
        {
            CountryofficeProgrammeReport cpr = new CountryofficeProgrammeReport();
            cpr.financialYear = db.FinancialYears.Find(financialYearId);
            cpr.amrefOffice = db.AmrefOffices.Find(officeId);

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
            string excelname = "Projects_Ended_In_" + cpr.financialYear.financialYearName + "_FY";
            ViewBag.filename = excelname;

            return View(cpr);
        }

        public ActionResult selectCountryAndFy()
        {

            FyProgrammeReport pr = new FyProgrammeReport();

            ViewBag.amrefOfficeId = new SelectList(pr.getAllAmrefOffices().OrderBy(o => o.amrefOfficeName), "Id", "amrefOfficeName");
            ViewBag.fincancialYearId = new SelectList(pr.allFinancialYears().OrderBy(f => f.financialYearName), "fincancialYearId", "financialYearName");
            return View(pr);
        }
    }
}
