using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModReport.Models;
using Aims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;using DotNet.Highcharts;
using DotNet.Highcharts.Enums;
using DotNet.Highcharts.Helpers;
using DotNet.Highcharts.Options;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModDonor.Models;
using Aims.Areas.ModLocation.Models;
using System.Web.UI.WebControls;
using System.IO;
using System.Web.UI;
using System.ComponentModel.DataAnnotations;

namespace Aims.Areas.ModReport.Controllers
{
    public class ProjectReportController : AimsController
    {
      private  AimsDataContext db = new AimsDataContext();
        // GET: /ModReport/ProjectReport/

      public ActionResult projectByProjectDonors(Guid financialYearId)
      {
          FinancialYear fy = new FinancialYear();
          fy = db.FinancialYears.Find(financialYearId);
          List<Project> projects = new List<Project>();
          List<ProjectDonor> pd = new List<ProjectDonor>();
          List<DonorCategoryType> dct = new List<DonorCategoryType>();
          List<ItemCount> ic = new List<ItemCount>();

          pd = (from io in db.ProjectDonors where DateTime.Compare(io.Project.endDate, fy.endDate) >= 0 select io).Distinct().ToList();

          foreach (var item in pd)
          {
              Project p = new Project();
              p = (from a in db.ProjectDonors where a.projectId.Equals(item.projectId) select a.Project).FirstOrDefault();

              if (!projects.Contains(p))
              {
                  projects.Add(p);
              }

              ItemCount i = new ItemCount();
              i.itemName = item.Donors.donorAbbrev;
              i.itemNumber = (from a in db.ProjectDonors where a.projectId.Equals(item.projectId) select a.Project).Count();
              ic.Add(i);
          }
          return View(ic);
      }

      public ActionResult projectByImplementingOffices(Guid financialYearId)
      {
          FinancialYear fy = new FinancialYear();
          fy = db.FinancialYears.Find(financialYearId);
          List<AmrefOffice> ao = new List<AmrefOffice>();
          List<ItemCount> ic = new List<ItemCount>();
          ao = (from io in db.ProjectImplementingOffices where DateTime.Compare(io.Projects.endDate, fy.endDate) >= 0 select io.AmrefOffices).Distinct().ToList();

          foreach (var item in ao)
          {
              ItemCount i = new ItemCount();
              i.itemName = item.amrefOfficeName;
              i.itemNumber = (from a in db.ProjectImplementingOffices where a.amrefOfficeId.Equals(item.Id) select a).Count();
              i.statusNumber = (from s in db.ProjectImplementingOffices where s.amrefOfficeId.Equals(item.Id) && s.Projects.projectStatuses.projectStatusName.Equals("Active") select s.Projects).Count();

              ic.Add(i);

          }
          Session["ic"] = ic.ToList();
          return View(ic);
      }

      public ActionResult exportImplementingOffices()
      {
          FinancialYear fy = new FinancialYear();
          List<AmrefOffice> ao = new List<AmrefOffice>();
          List<ItemCount> ic = new List<ItemCount>();
          ao = (from io in db.ProjectImplementingOffices where DateTime.Compare(io.Projects.endDate, fy.endDate) >= 0 select io.AmrefOffices).Distinct().ToList();
          
          //var ic = (List<ItemCount>) Session["ic"];

          GridView gv = new GridView();
          gv.DataSource = ic;
          gv.DataBind();
          Response.ClearContent();
          Response.Buffer = true;
          Response.AddHeader("content-disposition", "attachment; filename=Implementing Offices.xls");
          Response.ContentType = "application/ms-excel";
          Response.Charset = "";
          StringWriter sw = new StringWriter();
          HtmlTextWriter htw = new HtmlTextWriter(sw);
          gv.RenderControl(htw);
          Response.Output.Write(sw.ToString());
          Response.Flush();
          Response.End();

          return RedirectToAction("projectByImplementingOffices");
      }
        
      public ActionResult projectBySupportingOffices(Guid financialYearId)
      {
          FinancialYear fy = new FinancialYear();
          fy = db.FinancialYears.Find(financialYearId);
          List<AmrefOffice> ao = new List<AmrefOffice>();
          List<ItemCount> ic = new List<ItemCount>();
          ao = (from io in db.ProjectSupportOffices where DateTime.Compare(io.Projects.endDate, fy.endDate) >= 0 select io.AmrefOffices).Distinct().ToList();

          foreach (var item in ao)
          {
              ItemCount i = new ItemCount();
              i.itemName = item.amrefOfficeName;
              i.itemNumber = (from a in db.ProjectSupportOffices where a.amrefOfficeId.Equals(item.Id) select a).Count();
              i.statusNumber = (from s in db.ProjectSupportOffices where s.amrefOfficeId.Equals(item.Id) && s.Projects.projectStatuses.projectStatusName.Equals("Active") select s.Projects).Count();
              ic.Add(i);

          }
          ic.Distinct();

          return View(ic);
      }

      public ActionResult projectByStrategicDirections(Guid financialYearId)
      {

          FinancialYear fy = new FinancialYear();
          fy = db.FinancialYears.Find(financialYearId);
          List<StrategicDirection> sd = new List<StrategicDirection>();
          List<ItemCount> ic = new List<ItemCount>();
          sd = (from io in db.projectStrategicDirections where DateTime.Compare(io.Project.endDate, fy.endDate) >= 0 select io.StrategicDirections).Distinct().ToList();

          foreach (var item in sd)
          {
              ItemCount i = new ItemCount();
              i.itemName = item.strategicDirectionName;
              i.itemNumber = (from a in db.projectStrategicDirections where a.strategicDirectionId.Equals(item.strategicDirectionId) select a).Count();
              i.statusNumber = (from s in db.projectStrategicDirections where s.strategicDirectionId.Equals(item.strategicDirectionId) && s.Project.projectStatuses.projectStatusName.Equals("Active") select s.Project).Count();

              ic.Add(i);

          }

          
          return View(ic);
      }

      public ActionResult projectByHealthSystemBlocks(Guid financialYearId)
      {
          FinancialYear fy = new FinancialYear();
          fy = db.FinancialYears.Find(financialYearId);
          List<HealthSystemBlock> hsb = new List<HealthSystemBlock>();
          List<ItemCount> ic = new List<ItemCount>();
          hsb = (from sb in db.ProjectHeathSystemBlocks where DateTime.Compare(sb.Project.endDate, fy.endDate) >= 0 select sb.HealthSystemBlock).Distinct().ToList();

          foreach (var item in hsb)
          {
              ItemCount i = new ItemCount();
              i.itemName = item.healthSystemBlockName;
              i.itemNumber = (from a in db.ProjectHeathSystemBlocks where a.healthSystemBlockId.Equals(item.healthSystemBlockId) select a).Count();
              i.statusNumber = (from s in db.ProjectHeathSystemBlocks where s.healthSystemBlockId.Equals(item.healthSystemBlockId) && s.Project.projectStatuses.projectStatusName.Equals("Active") select s.HealthSystemBlock).Count();

              ic.Add(i);

          }

          return View(ic);
      }

      public ActionResult projectByProjectCountries(Guid financialYearId)
      {
          FinancialYear fy = new FinancialYear();
          fy = db.FinancialYears.Find(financialYearId);
          List<ProjectCountry> prc = new List<ProjectCountry>();
          List<Country> coun = new List<Country>();
          List<ItemCount> ic = new List<ItemCount>();
          coun = (from pc in db.ProjectCountries where DateTime.Compare(pc.Projects.endDate, fy.endDate) >= 0 select pc.Countrys).Distinct().ToList();

          foreach (var item in prc)
          {
              ItemCount i = new ItemCount();
              i.itemName = item.Countrys.countryName;
              i.itemNumber = (from a in db.ProjectCountries where a.countryId.Equals(item.countryId) select a).Count();
              i.statusNumber = (from s in db.ProjectCountries where s.countryId.Equals(item.countryId) && s.Projects.projectStatuses.projectStatusName.Equals("Active") select s.Projects).Count();

              ic.Add(i);

          }

          return View(ic);
      }

      public ActionResult countryOfficeGraph(Guid Id)
        {
            

            ProjectReport pr = new ProjectReport();
            ItemCount ic = new ItemCount();
            ic = pr.getProjectBySupportingOffices(Id);
            pr.itemCount = ic;

            var xCurrency = pr.itemCount.budget.Select(b => b.currencyType).ToArray();
            var yAmount = pr.itemCount.budget.Select(b =>new object[] {b.amount}).ToArray();

            Highcharts chart = new Highcharts("Chart")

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
            FinancialYear fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            List<AmrefOffice> ao = new List<AmrefOffice>();
            List<ItemCount> ic = new List<ItemCount>();
            ao = (from io in db.ProjectImplementingOffices where DateTime.Compare(io.Projects.endDate, fy.endDate) >= 0 select io.AmrefOffices).Distinct().ToList();

            foreach (var item in ao)
            {
                ItemCount i = new ItemCount();
                i.itemName = item.amrefOfficeName;
                i.itemNumber = (from a in db.ProjectImplementingOffices where a.amrefOfficeId.Equals(item.Id) select a).Count();
                i.statusNumber = (from s in db.ProjectImplementingOffices where s.amrefOfficeId.Equals(item.Id) && s.Projects.projectStatuses.projectStatusName.Equals("Active") select s.Projects).Count();

                ic.Add(i);

            }
              var xOffices = ao.Select(i => i.amrefOfficeName).ToArray();
              var yProjects = ic.Select(i => new object[] {i.itemNumber}).ToArray();

              var chart = new Highcharts("chart")
                    .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
                    .SetTitle(new Title { Text = "Projects By Implementing Offices" })
                    .SetXAxis(new XAxis { Categories = xOffices })
                    .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
                    .SetSeries(new[]
                    {
                        new Series {Name = "Number", Data = new Data(yProjects)}
                    });
            
          return View(chart);
        }

      public ActionResult projectSupportingOfficesChart(Guid financialYearId)
      {
          FinancialYear fy = new FinancialYear();
          fy = db.FinancialYears.Find(financialYearId);
          List<ProjectSupportOffice> pio = new List<ProjectSupportOffice>();
          List<Project> projects = new List<Project>();
          List<AmrefOffice> amrefOffices = new List<AmrefOffice>();
          List<ItemCount> ic = new List<ItemCount>();

          amrefOffices = (from io in db.ProjectSupportOffices where DateTime.Compare(io.Projects.endDate, fy.endDate) >= 0 select io.AmrefOffices).Distinct().ToList();

          foreach (var item in amrefOffices)
          {
              Project p = new Project();
              p = (from a in db.ProjectSupportOffices where a.amrefOfficeId.Equals(item.Id) select a.Projects).FirstOrDefault();

              if (!projects.Contains(p))
              {
                  projects.Add(p);
              }

              ItemCount i = new ItemCount();
              i.itemName = item.amrefOfficeName;
              i.itemNumber = (from a in db.ProjectSupportOffices where a.amrefOfficeId.Equals(item.Id) select a).Count();
              ic.Add(i);

          }

          var xOffices = amrefOffices.Select(i => i.amrefOfficeName).ToArray();
          var yProjects = ic.Select(i => new object[] { i.itemNumber }).ToArray();

          var chart = new Highcharts("chart")
                .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
                .SetTitle(new Title { Text = "Projects By Supporting Offices" })
                .SetXAxis(new XAxis { Categories = xOffices })
                .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
                .SetSeries(new[]
                    {
                        new Series {Name = "Number", Data = new Data(yProjects)}
                    });
          return View(chart);
      }

      public ActionResult projectStrategicDirectionsChart(Guid financialYearId)
      {
          FinancialYear fy = new FinancialYear();
          fy = db.FinancialYears.Find(financialYearId);
          List<StrategicDirection> sd = new List<StrategicDirection>();
          List<Project> projects = new List<Project>();
          List<ProjectStrategicDirection> psd = new List<ProjectStrategicDirection>();
          List<ItemCount> ic = new List<ItemCount>();

          sd = (from io in db.projectStrategicDirections where DateTime.Compare(io.Project.endDate, fy.endDate) >= 0 select io.StrategicDirections).Distinct().ToList();

          foreach (var item in sd)
          {
              Project p = new Project();
              p = (from a in db.projectStrategicDirections where a.strategicDirectionId.Equals(item.strategicDirectionId) select a.Project).FirstOrDefault();
              
              if (!projects.Contains(p))
              {
                  projects.Add(p);
              }

              ItemCount i = new ItemCount();
              i.itemName = item.strategicDirectionName;
              i.itemNumber = (from a in db.projectStrategicDirections where a.strategicDirectionId.Equals(item.strategicDirectionId) select a).Count();
              ic.Add(i);

          }

          var xOffices = sd.Select(i => i.strategicDirectionName).ToArray();
          var yProjects = ic.Select(i => new object[] { i.itemNumber }).ToArray();

          var chart = new Highcharts("chart")
                .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
                .SetTitle(new Title { Text = "Projects By Strategic Directions" })
                .SetXAxis(new XAxis { Categories = xOffices })
                .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
                .SetSeries(new[]
                    {
                        new Series {Name = "Number", Data = new Data(yProjects)}
                    });

          return View(chart);
      }

      public ActionResult projectHealthSystemBlocksChart(Guid financialYearId)
      {
          FinancialYear fy = new FinancialYear();
          fy = db.FinancialYears.Find(financialYearId);
          List<HealthSystemBlock> hsb = new List<HealthSystemBlock>();
          List<Project> projects = new List<Project>();
          List<ProjectHeathSystemBlock> phsb = new List<ProjectHeathSystemBlock>();
          List<ItemCount> ic = new List<ItemCount>();

          hsb = (from io in db.ProjectHeathSystemBlocks where DateTime.Compare(io.Project.endDate, fy.endDate) >= 0 select io.HealthSystemBlock).Distinct().ToList();

          foreach (var item in hsb)
          {
              Project p = new Project();
              p = (from a in db.ProjectHeathSystemBlocks where a.healthSystemBlockId.Equals(item.healthSystemBlockId) select a.Project).FirstOrDefault();

              if (!projects.Contains(p))
              {
                  projects.Add(p);
              }

              ItemCount i = new ItemCount();
              i.itemName = item.healthSystemBlockName;
              i.itemNumber = (from a in db.ProjectHeathSystemBlocks where a.healthSystemBlockId.Equals(item.healthSystemBlockId) select a).Count();
              ic.Add(i);

          }

          var xOffices = hsb.Select(i => i.healthSystemBlockName).ToArray();
          var yProjects = ic.Select(i => new object[] { i.itemNumber }).ToArray();

          var chart = new Highcharts("chart")
                .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
                .SetTitle(new Title { Text = "Projects By Health System Blocks" })
                .SetXAxis(new XAxis { Categories = xOffices })
                .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
                .SetSeries(new[]
                    {
                        new Series {Name = "Number", Data = new Data(yProjects)}
                    });

          return View(chart);
      }

      public ActionResult projectCountriesChart(Guid financialYearId)
      {
          FinancialYear fy = new FinancialYear();
          fy = db.FinancialYears.Find(financialYearId);
          List<Project> projects = new List<Project>();
          List<ProjectCountry> prc = new List<ProjectCountry>();
          List<ItemCount> ic = new List<ItemCount>();

          prc = (from io in db.ProjectCountries where DateTime.Compare(io.Projects.endDate, fy.endDate) >= 0 select io).Distinct().ToList();

          foreach (var item in prc)
          {
              Project p = new Project();
              p = (from a in db.ProjectCountries where a.countryId.Equals(item.countryId) select a.Projects).FirstOrDefault();

              if (!projects.Contains(p))
              {
                  projects.Add(p);
              }

              ItemCount i = new ItemCount();
              i.itemName = item.Countrys.countryName;
              i.itemNumber = (from a in db.ProjectCountries where a.countryId.Equals(item.countryId) select a).Count();
              ic.Add(i);
          }

          var xOffices = prc.Select(i => i.Countrys.countryName).ToArray();
          var yProjects = ic.Select(i => new object[] { i.itemNumber }).ToArray();

          var chart = new Highcharts("chart")
                .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
                .SetTitle(new Title { Text = "Projects By Health System Blocks" })
                .SetXAxis(new XAxis { Categories = xOffices })
                .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
                .SetSeries(new[]
                    {
                        new Series {Name = "Number", Data = new Data(yProjects)}
                    });

          return View(chart);
      }

        public ActionResult projectDonorsChart(Guid financialYearId)
      {
          FinancialYear fy = new FinancialYear();
          fy = db.FinancialYears.Find(financialYearId);
          List<Project> projects = new List<Project>();
          List<ProjectDonor> pd = new List<ProjectDonor>();
          List<DonorCategoryType> dct = new List<DonorCategoryType>();
          List<ItemCount> ic = new List<ItemCount>();

          pd = (from io in db.ProjectDonors where DateTime.Compare(io.Project.endDate, fy.endDate) >= 0 select io).Distinct().ToList();

          foreach (var item in pd)
          {
              Project p = new Project();
              p = (from a in db.ProjectDonors where a.projectId.Equals(item.projectId) select a.Project).FirstOrDefault();

              if (!projects.Contains(p))
              {
                  projects.Add(p);
              }

              ItemCount i = new ItemCount();
              i.itemName = item.Donors.donorAbbrev;
              i.itemNumber = (from a in db.ProjectDonors where a.projectId.Equals(item.projectId) select a.Project).Count();
              ic.Add(i);
          }

          var xOffices = pd.Select(i => i.Donors.donorAbbrev).ToArray();
          var yProjects = ic.Select(i => new object[] { i.itemNumber }).ToArray();

          var chart = new Highcharts("chart")
                .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
                .SetTitle(new Title { Text = "Projects By Project Donors" })
                .SetXAxis(new XAxis { Categories = xOffices })
                .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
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
