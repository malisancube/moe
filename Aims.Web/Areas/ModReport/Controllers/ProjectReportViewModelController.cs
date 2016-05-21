using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModReport.ViewModels;
using Aims.Models;
using DotNet.Highcharts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;

namespace Aims.Areas.ModReport.Controllers
{
    public class ProjectReportViewModelController : AimsController
    {
        //
        // GET: /ModReport/ProjectReportViewModel/
        private AimsDataContext db = new AimsDataContext();
        public ActionResult projectReportCharts(Guid financialYearId)
        {
            ProjectReportViewModel prv = new ProjectReportViewModel();

            prv.projectImplementingOfficesChart =prv.getProjectSupportingOfficesChart(financialYearId);

            prv.projectSupportingOfficesChart =prv.getProjectSupportingOfficesChart(financialYearId);

            prv.projectStrategicDirectionsChart =prv.getProjectStrategicDirectionsChart(financialYearId);

            prv.projectHealthSystemBlocksChart =prv.getProjectHealthSystemBlocksChart(financialYearId);

            //prv.projectCountriesChart =prv.getProjectCountriesChart(financialYearId);

            prv.projectDonorsChart = prv.getProjectDonorsChart(financialYearId);

            return View(prv);
        }

        //
        // GET: /ModReport/ProjectReportViewModel/Details/5

        public ActionResult projectReportTables(Guid financialYearId)
        {
            ProjectReportViewModel prv = new ProjectReportViewModel();

            prv.projectByDonors = prv.getProjectByDonors(financialYearId);

            prv.projectByImplementingOffices = prv.getProjectByImplementingOffices(financialYearId);

            prv.projectBySupportingOffices = prv.getProjectBySupportingOffices(financialYearId);

            prv.projectByStrategicDirections = prv.getProjectByStrategicDirections(financialYearId);

            prv.projectByHealthSystemBlocks = prv.getProjectByHealthSystemBlocks(financialYearId);

            //prv.projectByProjectCountries = prv.getProjectByProjectCountries(financialYearId);

            return View(prv);
        }

        //
        // GET: /ModReport/ProjectReportViewModel/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModReport/ProjectReportViewModel/Create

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
        // GET: /ModReport/ProjectReportViewModel/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/ProjectReportViewModel/Edit/5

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
        // GET: /ModReport/ProjectReportViewModel/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/ProjectReportViewModel/Delete/5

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
