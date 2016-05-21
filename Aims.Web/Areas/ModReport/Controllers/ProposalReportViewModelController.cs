//using Aims.Areas.ModReport.ViewModels;
//using Aims.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using System.Web.Mvc;

//namespace Aims.Areas.ModReport.Controllers
//{
//    public class ProposalReportViewModelController : AimsController
//    {
//        //
//        // GET: /ModReport/ProposalReportViewModel/
//        private AimsDataContext db = new AimsDataContext();
//        public ActionResult proposalReportCharts(Guid financialYearId)
//        {
//            ProposalReportViewModel prv = new ProposalReportViewModel();

//            prv.proposalDonorCategoryChart = prv.getProposalDonorCategoryChart(financialYearId);
//            prv.proposalImplementingOfficesChart = prv.getProposalImplementingOfficesChart(financialYearId);
//            prv.proposalStrategicDirectionsChart = prv.getProposalStrategicDirectionsChart(financialYearId);
//            prv.proposalSubmittingOfficeChart = prv.getProposalSubmittingOfficeChart(financialYearId);
//            prv.proposalSupportingOfficeChart = prv.getProposalSupportingOfficeChart(financialYearId);
            
//            return View(prv);
//        }

//        public ActionResult proposalReportTables(Guid financialYearId)
//        {
//            ProposalReportViewModel prv = new ProposalReportViewModel();

//            prv.proposalByDonorCategory = prv.getProposalByDonorCategory(financialYearId);
//            prv.proposalByImplementingOffice = prv.getProposalByImplementingOffice(financialYearId);
//            prv.proposalByStrategicDirection = prv.getProposalByStrategicDirection(financialYearId);
//            prv.proposalBySubmittingOffice = prv.getProposalBySubmittingOffice(financialYearId);
//            prv.proposalBySupportingOffice = prv.getProposalBySupportingOffice(financialYearId);

//            return View(prv);
//        }

//        //
//        // GET: /ModReport/ProposalReportViewModel/Details/5

//        public ActionResult Details(int id)
//        {
//            return View();
//        }

//        //
//        // GET: /ModReport/ProposalReportViewModel/Create

//        public ActionResult Create()
//        {
//            return View();
//        }

//        //
//        // POST: /ModReport/ProposalReportViewModel/Create

//        [HttpPost]
//        public ActionResult Create(FormCollection collection)
//        {
//            try
//            {
//                // TODO: Add insert logic here

//                return RedirectToAction("Index");
//            }
//            catch
//            {
//                return View();
//            }
//        }

//        //
//        // GET: /ModReport/ProposalReportViewModel/Edit/5

//        public ActionResult Edit(int id)
//        {
//            return View();
//        }

//        //
//        // POST: /ModReport/ProposalReportViewModel/Edit/5

//        [HttpPost]
//        public ActionResult Edit(int id, FormCollection collection)
//        {
//            try
//            {
//                // TODO: Add update logic here

//                return RedirectToAction("Index");
//            }
//            catch
//            {
//                return View();
//            }
//        }

//        //
//        // GET: /ModReport/ProposalReportViewModel/Delete/5

//        public ActionResult Delete(int id)
//        {
//            return View();
//        }

//        //
//        // POST: /ModReport/ProposalReportViewModel/Delete/5

//        [HttpPost]
//        public ActionResult Delete(int id, FormCollection collection)
//        {
//            try
//            {
//                // TODO: Add delete logic here

//                return RedirectToAction("Index");
//            }
//            catch
//            {
//                return View();
//            }
//        }
//    }
//}
