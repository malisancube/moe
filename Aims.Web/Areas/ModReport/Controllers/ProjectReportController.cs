namespace Aims.Areas.ModReport.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.UI;
    using System.Web.UI.WebControls;
    using Aims.Models;
    using DotNet.Highcharts;
    using DotNet.Highcharts.Enums;
    using DotNet.Highcharts.Helpers;
    using DotNet.Highcharts.Options;
    using ModAmrefOffice.Models;
    using ModBusinessPlan.Models;
    using ModDonor.Models;
    using Models;
    using ModLocation.Models;
    using ModProject.Models;

    public class ProjectReportController : Controller
    {
        private readonly AimsDataContext db = new AimsDataContext();
        // GET: /ModReport/ProjectReport/

        public ActionResult projectByProjectDonors(Guid financialYearId)
        {
            var fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            var projects = new List<Project>();
            var pd = new List<ProjectDonor>();
            var dct = new List<DonorCategoryType>();
            var ic = new List<ItemCount>();

            pd =
                (from io in db.ProjectDonors where DateTime.Compare(io.Project.endDate, fy.endDate) >= 0 select io)
                    .Distinct().ToList();

            foreach (var item in pd)
            {
                var p = new Project();
                p =
                    (from a in db.ProjectDonors where a.projectId.Equals(item.projectId) select a.Project)
                        .FirstOrDefault();

                if (!projects.Contains(p))
                {
                    projects.Add(p);
                }

                var i = new ItemCount();
                i.itemName = item.Donors.donorAbbrev;
                i.itemNumber =
                    (from a in db.ProjectDonors where a.projectId.Equals(item.projectId) select a.Project).Count();
                ic.Add(i);
            }
            return View(ic);
        }

        public ActionResult projectByImplementingOffices(Guid financialYearId)
        {
            var fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            var ao = new List<AmrefOffice>();
            var ic = new List<ItemCount>();
            ao = (from io in db.ProjectImplementingOffices
                where DateTime.Compare(io.Projects.endDate, fy.endDate) >= 0
                select io.AmrefOffices).Distinct().ToList();

            foreach (var item in ao)
            {
                var i = new ItemCount();
                i.itemName = item.amrefOfficeName;
                i.itemNumber =
                    (from a in db.ProjectImplementingOffices where a.amrefOfficeId.Equals(item.amrefOfficeId) select a)
                        .Count();
                i.statusNumber = (from s in db.ProjectImplementingOffices
                    where
                        s.amrefOfficeId.Equals(item.amrefOfficeId) &&
                        s.Projects.projectStatuses.projectStatusName.Equals("Active")
                    select s.Projects).Count();

                ic.Add(i);
            }
            Session["ic"] = ic.ToList();
            return View(ic);
        }

        public ActionResult exportImplementingOffices()
        {
            var fy = new FinancialYear();
            var ao = new List<AmrefOffice>();
            var ic = new List<ItemCount>();
            ao = (from io in db.ProjectImplementingOffices
                where DateTime.Compare(io.Projects.endDate, fy.endDate) >= 0
                select io.AmrefOffices).Distinct().ToList();

            //var ic = (List<ItemCount>) Session["ic"];

            var gv = new GridView();
            gv.DataSource = ic;
            gv.DataBind();
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=Implementing Offices.xls");
            Response.ContentType = "application/ms-excel";
            Response.Charset = "";
            var sw = new StringWriter();
            var htw = new HtmlTextWriter(sw);
            gv.RenderControl(htw);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();

            return RedirectToAction("projectByImplementingOffices");
        }

        public ActionResult projectBySupportingOffices(Guid financialYearId)
        {
            var fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            var ao = new List<AmrefOffice>();
            var ic = new List<ItemCount>();
            ao =
                (from io in db.ProjectSupportOffices
                    where DateTime.Compare(io.Projects.endDate, fy.endDate) >= 0
                    select io.AmrefOffices).Distinct().ToList();

            foreach (var item in ao)
            {
                var i = new ItemCount();
                i.itemName = item.amrefOfficeName;
                i.itemNumber =
                    (from a in db.ProjectSupportOffices where a.amrefOfficeId.Equals(item.amrefOfficeId) select a).Count
                        ();
                i.statusNumber = (from s in db.ProjectSupportOffices
                    where
                        s.amrefOfficeId.Equals(item.amrefOfficeId) &&
                        s.Projects.projectStatuses.projectStatusName.Equals("Active")
                    select s.Projects).Count();
                ic.Add(i);
            }
            ic.Distinct();

            return View(ic);
        }

        public ActionResult projectByStrategicDirections(Guid financialYearId)
        {
            var fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            var sd = new List<StrategicDirection>();
            var ic = new List<ItemCount>();
            sd = (from io in db.projectStrategicDirections
                where DateTime.Compare(io.Project.endDate, fy.endDate) >= 0
                select io.StrategicDirections).Distinct().ToList();

            foreach (var item in sd)
            {
                var i = new ItemCount();
                i.itemName = item.strategicDirectionName;
                i.itemNumber =
                    (from a in db.projectStrategicDirections
                        where a.strategicDirectionId.Equals(item.strategicDirectionId)
                        select a).Count();
                i.statusNumber = (from s in db.projectStrategicDirections
                    where
                        s.strategicDirectionId.Equals(item.strategicDirectionId) &&
                        s.Project.projectStatuses.projectStatusName.Equals("Active")
                    select s.Project).Count();

                ic.Add(i);
            }


            return View(ic);
        }

        public ActionResult projectByHealthSystemBlocks(Guid financialYearId)
        {
            var fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            var hsb = new List<HealthSystemBlock>();
            var ic = new List<ItemCount>();
            hsb = (from sb in db.ProjectHeathSystemBlocks
                where DateTime.Compare(sb.Project.endDate, fy.endDate) >= 0
                select sb.HealthSystemBlock).Distinct().ToList();

            foreach (var item in hsb)
            {
                var i = new ItemCount();
                i.itemName = item.healthSystemBlockName;
                i.itemNumber =
                    (from a in db.ProjectHeathSystemBlocks
                        where a.healthSystemBlockId.Equals(item.healthSystemBlockId)
                        select a).Count();
                i.statusNumber = (from s in db.ProjectHeathSystemBlocks
                    where
                        s.healthSystemBlockId.Equals(item.healthSystemBlockId) &&
                        s.Project.projectStatuses.projectStatusName.Equals("Active")
                    select s.HealthSystemBlock).Count();

                ic.Add(i);
            }

            return View(ic);
        }

        public ActionResult projectByProjectCountries(Guid financialYearId)
        {
            var fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            var prc = new List<ProjectCountry>();
            var coun = new List<Country>();
            var ic = new List<ItemCount>();
            coun =
                (from pc in db.ProjectCountries
                    where DateTime.Compare(pc.Projects.endDate, fy.endDate) >= 0
                    select pc.Countrys).Distinct().ToList();

            foreach (var item in prc)
            {
                var i = new ItemCount();
                i.itemName = item.Countrys.countryName;
                i.itemNumber = (from a in db.ProjectCountries where a.countryId.Equals(item.countryId) select a).Count();
                i.statusNumber = (from s in db.ProjectCountries
                    where
                        s.countryId.Equals(item.countryId) &&
                        s.Projects.projectStatuses.projectStatusName.Equals("Active")
                    select s.Projects).Count();

                ic.Add(i);
            }

            return View(ic);
        }

        public ActionResult countryOfficeGraph(Guid Id)
        {
            var pr = new ProjectReport();
            var ic = new ItemCount();
            ic = pr.getProjectBySupportingOffices(Id);
            pr.itemCount = ic;

            var xCurrency = pr.itemCount.budget.Select(b => b.currencyType).ToArray();
            var yAmount = pr.itemCount.budget.Select(b => new object[] {b.amount}).ToArray();

            var chart = new Highcharts("Chart")
                .SetXAxis(new XAxis
                {
                    Categories = xCurrency
                })
                .SetSeries(new Series
                {
                    Data = new Data(yAmount)
                });


            return View(chart);
        }

        //Highchart Representations

        public ActionResult projectImplementingOfficesChart(Guid financialYearId)
        {
            var fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            var ao = new List<AmrefOffice>();
            var ic = new List<ItemCount>();
            ao = (from io in db.ProjectImplementingOffices
                where DateTime.Compare(io.Projects.endDate, fy.endDate) >= 0
                select io.AmrefOffices).Distinct().ToList();

            foreach (var item in ao)
            {
                var i = new ItemCount();
                i.itemName = item.amrefOfficeName;
                i.itemNumber =
                    (from a in db.ProjectImplementingOffices where a.amrefOfficeId.Equals(item.amrefOfficeId) select a)
                        .Count();
                i.statusNumber = (from s in db.ProjectImplementingOffices
                    where
                        s.amrefOfficeId.Equals(item.amrefOfficeId) &&
                        s.Projects.projectStatuses.projectStatusName.Equals("Active")
                    select s.Projects).Count();

                ic.Add(i);
            }
            var xOffices = ao.Select(i => i.amrefOfficeName).ToArray();
            var yProjects = ic.Select(i => new object[] {i.itemNumber}).ToArray();

            var chart = new Highcharts("chart")
                .InitChart(new Chart {DefaultSeriesType = ChartTypes.Column})
                .SetTitle(new Title {Text = "Projects By Implementing Offices"})
                .SetXAxis(new XAxis {Categories = xOffices})
                .SetYAxis(new YAxis {Title = new YAxisTitle {Text = "Number of Projects"}})
                .SetSeries(new[]
                {
                    new Series {Name = "Number", Data = new Data(yProjects)}
                });

            return View(chart);
        }

        public ActionResult projectSupportingOfficesChart(Guid financialYearId)
        {
            var fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            var pio = new List<ProjectSupportOffice>();
            var projects = new List<Project>();
            var amrefOffices = new List<AmrefOffice>();
            var ic = new List<ItemCount>();

            amrefOffices =
                (from io in db.ProjectSupportOffices
                    where DateTime.Compare(io.Projects.endDate, fy.endDate) >= 0
                    select io.AmrefOffices).Distinct().ToList();

            foreach (var item in amrefOffices)
            {
                var p = new Project();
                p =
                    (from a in db.ProjectSupportOffices
                        where a.amrefOfficeId.Equals(item.amrefOfficeId)
                        select a.Projects).FirstOrDefault();

                if (!projects.Contains(p))
                {
                    projects.Add(p);
                }

                var i = new ItemCount();
                i.itemName = item.amrefOfficeName;
                i.itemNumber =
                    (from a in db.ProjectSupportOffices where a.amrefOfficeId.Equals(item.amrefOfficeId) select a).Count
                        ();
                ic.Add(i);
            }

            var xOffices = amrefOffices.Select(i => i.amrefOfficeName).ToArray();
            var yProjects = ic.Select(i => new object[] {i.itemNumber}).ToArray();

            var chart = new Highcharts("chart")
                .InitChart(new Chart {DefaultSeriesType = ChartTypes.Column})
                .SetTitle(new Title {Text = "Projects By Supporting Offices"})
                .SetXAxis(new XAxis {Categories = xOffices})
                .SetYAxis(new YAxis {Title = new YAxisTitle {Text = "Number of Projects"}})
                .SetSeries(new[]
                {
                    new Series {Name = "Number", Data = new Data(yProjects)}
                });
            return View(chart);
        }

        public ActionResult projectStrategicDirectionsChart(Guid financialYearId)
        {
            var fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            var sd = new List<StrategicDirection>();
            var projects = new List<Project>();
            var psd = new List<ProjectStrategicDirection>();
            var ic = new List<ItemCount>();

            sd = (from io in db.projectStrategicDirections
                where DateTime.Compare(io.Project.endDate, fy.endDate) >= 0
                select io.StrategicDirections).Distinct().ToList();

            foreach (var item in sd)
            {
                var p = new Project();
                p =
                    (from a in db.projectStrategicDirections
                        where a.strategicDirectionId.Equals(item.strategicDirectionId)
                        select a.Project).FirstOrDefault();

                if (!projects.Contains(p))
                {
                    projects.Add(p);
                }

                var i = new ItemCount();
                i.itemName = item.strategicDirectionName;
                i.itemNumber =
                    (from a in db.projectStrategicDirections
                        where a.strategicDirectionId.Equals(item.strategicDirectionId)
                        select a).Count();
                ic.Add(i);
            }

            var xOffices = sd.Select(i => i.strategicDirectionName).ToArray();
            var yProjects = ic.Select(i => new object[] {i.itemNumber}).ToArray();

            var chart = new Highcharts("chart")
                .InitChart(new Chart {DefaultSeriesType = ChartTypes.Column})
                .SetTitle(new Title {Text = "Projects By Strategic Directions"})
                .SetXAxis(new XAxis {Categories = xOffices})
                .SetYAxis(new YAxis {Title = new YAxisTitle {Text = "Number of Projects"}})
                .SetSeries(new[]
                {
                    new Series {Name = "Number", Data = new Data(yProjects)}
                });

            return View(chart);
        }

        public ActionResult projectHealthSystemBlocksChart(Guid financialYearId)
        {
            var fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            var hsb = new List<HealthSystemBlock>();
            var projects = new List<Project>();
            var phsb = new List<ProjectHeathSystemBlock>();
            var ic = new List<ItemCount>();

            hsb = (from io in db.ProjectHeathSystemBlocks
                where DateTime.Compare(io.Project.endDate, fy.endDate) >= 0
                select io.HealthSystemBlock).Distinct().ToList();

            foreach (var item in hsb)
            {
                var p = new Project();
                p =
                    (from a in db.ProjectHeathSystemBlocks
                        where a.healthSystemBlockId.Equals(item.healthSystemBlockId)
                        select a.Project).FirstOrDefault();

                if (!projects.Contains(p))
                {
                    projects.Add(p);
                }

                var i = new ItemCount();
                i.itemName = item.healthSystemBlockName;
                i.itemNumber =
                    (from a in db.ProjectHeathSystemBlocks
                        where a.healthSystemBlockId.Equals(item.healthSystemBlockId)
                        select a).Count();
                ic.Add(i);
            }

            var xOffices = hsb.Select(i => i.healthSystemBlockName).ToArray();
            var yProjects = ic.Select(i => new object[] {i.itemNumber}).ToArray();

            var chart = new Highcharts("chart")
                .InitChart(new Chart {DefaultSeriesType = ChartTypes.Column})
                .SetTitle(new Title {Text = "Projects By Health System Blocks"})
                .SetXAxis(new XAxis {Categories = xOffices})
                .SetYAxis(new YAxis {Title = new YAxisTitle {Text = "Number of Projects"}})
                .SetSeries(new[]
                {
                    new Series {Name = "Number", Data = new Data(yProjects)}
                });

            return View(chart);
        }

        public ActionResult projectCountriesChart(Guid financialYearId)
        {
            var fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            var projects = new List<Project>();
            var prc = new List<ProjectCountry>();
            var ic = new List<ItemCount>();

            prc =
                (from io in db.ProjectCountries where DateTime.Compare(io.Projects.endDate, fy.endDate) >= 0 select io)
                    .Distinct().ToList();

            foreach (var item in prc)
            {
                var p = new Project();
                p =
                    (from a in db.ProjectCountries where a.countryId.Equals(item.countryId) select a.Projects)
                        .FirstOrDefault();

                if (!projects.Contains(p))
                {
                    projects.Add(p);
                }

                var i = new ItemCount();
                i.itemName = item.Countrys.countryName;
                i.itemNumber = (from a in db.ProjectCountries where a.countryId.Equals(item.countryId) select a).Count();
                ic.Add(i);
            }

            var xOffices = prc.Select(i => i.Countrys.countryName).ToArray();
            var yProjects = ic.Select(i => new object[] {i.itemNumber}).ToArray();

            var chart = new Highcharts("chart")
                .InitChart(new Chart {DefaultSeriesType = ChartTypes.Column})
                .SetTitle(new Title {Text = "Projects By Health System Blocks"})
                .SetXAxis(new XAxis {Categories = xOffices})
                .SetYAxis(new YAxis {Title = new YAxisTitle {Text = "Number of Projects"}})
                .SetSeries(new[]
                {
                    new Series {Name = "Number", Data = new Data(yProjects)}
                });

            return View(chart);
        }

        public ActionResult projectDonorsChart(Guid financialYearId)
        {
            var fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            var projects = new List<Project>();
            var pd = new List<ProjectDonor>();
            var dct = new List<DonorCategoryType>();
            var ic = new List<ItemCount>();

            pd =
                (from io in db.ProjectDonors where DateTime.Compare(io.Project.endDate, fy.endDate) >= 0 select io)
                    .Distinct().ToList();

            foreach (var item in pd)
            {
                var p = new Project();
                p =
                    (from a in db.ProjectDonors where a.projectId.Equals(item.projectId) select a.Project)
                        .FirstOrDefault();

                if (!projects.Contains(p))
                {
                    projects.Add(p);
                }

                var i = new ItemCount();
                i.itemName = item.Donors.donorAbbrev;
                i.itemNumber =
                    (from a in db.ProjectDonors where a.projectId.Equals(item.projectId) select a.Project).Count();
                ic.Add(i);
            }

            var xOffices = pd.Select(i => i.Donors.donorAbbrev).ToArray();
            var yProjects = ic.Select(i => new object[] {i.itemNumber}).ToArray();

            var chart = new Highcharts("chart")
                .InitChart(new Chart {DefaultSeriesType = ChartTypes.Column})
                .SetTitle(new Title {Text = "Projects By Project Donors"})
                .SetXAxis(new XAxis {Categories = xOffices})
                .SetYAxis(new YAxis {Title = new YAxisTitle {Text = "Number of Projects"}})
                .SetSeries(new[]
                {
                    new Series {Name = "Number", Data = new Data(yProjects)}
                });

            return View(chart);
        }

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModReport/ProjectReport/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModReport/ProjectReport/Create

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
        // GET: /ModReport/ProjectReport/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/ProjectReport/Edit/5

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
        // GET: /ModReport/ProjectReport/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/ProjectReport/Delete/5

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