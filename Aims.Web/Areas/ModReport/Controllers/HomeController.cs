using Aims.Areas.ModReport.ViewModels;
using Aims.Models;
using DotNet.Highcharts;
using DotNet.Highcharts.Enums;
using DotNet.Highcharts.Helpers;
using DotNet.Highcharts.Options;
using DotNet.Highcharts.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Web.Controllers;

namespace Aims.Areas.ModReport.Controllers
{
    public class HomeController : AimsController
    {
        //
        // GET: /ModReport/Home/

        public ActionResult Index()
        {
            GeneralReport gr = new GeneralReport();

            gr.proposalreport.ProposalsBySuccessRate = gr.proposalreport.getProposalsSuccessRate().OrderBy(s => s.itemName).ToList();
            gr.programmereport.CountryOfficeProjectCount = gr.programmereport.getCountryOfficeProjectCount().OrderBy(c => c.itemName).ToList();

            //Proposal by successrate
            var xSR = gr.proposalreport.ProposalsBySuccessRate.Select(i => i.itemName).ToArray();
            var ySRCounts = gr.proposalreport.ProposalsBySuccessRate.Select(i => new object[] { i.itemNumber }).ToArray();

            //instanciate an object of the Highcharts type
            gr.proposalreport.ProposalsBySuccessRateChart = new Highcharts("SRchart")
                //define the type of chart 
                        .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
                //overall Title of the chart 
                        .SetTitle(new Title { Text = "Proposal by Success Rate" + gr.proposalreport.getAllProposalsInCurrentFinancialYear().Count().ToString() })
                //small label below the main Title
                        .SetSubtitle(new Subtitle { Text = "Status Rate" })
                //load the X values
                        .SetXAxis(new XAxis { Categories = xSR })
                //set the Y title
                        .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "No of Proposals" } })
                        .SetTooltip(new Tooltip
                        {
                            Enabled = true,
                            Formatter = @"function() { return '<b>'+ this.series.name +'</b><br/>'+ this.x +': '+ this.y; }"
                        })
                        .SetPlotOptions(new PlotOptions
                        {
                            Line = new PlotOptionsLine
                            {
                                DataLabels = new PlotOptionsLineDataLabels
                                {
                                    Enabled = true
                                },
                                EnableMouseTracking = true
                            }
                        })
                //load the Y values 
                        .SetSeries(new[]
                    {
                        new Series {Name = "Proposals", Data = new Data(ySRCounts),Color = System.Drawing.Color.Red},
                            //you can add more y data to create a second line
                            // new Series { Name = "Other Name", Data = new Data(OtherData) }
                    });

            //Country office project count
            var xCO = gr.programmereport.CountryOfficeProjectCount.Select(i => i.itemName).ToArray();
            var yCOCounts = gr.programmereport.CountryOfficeProjectCount.Select(i => new object[] { i.itemNumber }).ToArray();

            //instanciate an object of the Highcharts type
            gr.programmereport.CountryOfficeProjectCountChart = new Highcharts("COchart")
                //define the type of chart 
                        .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
                //overall Title of the chart 
                        .SetTitle(new Title { Text = "Project Distribution by Country Office" })
                //small label below the main Title
                        .SetSubtitle(new Subtitle { Text = "Country Office" })
                //load the X values
                        .SetXAxis(new XAxis { Categories = xCO })
                //set the Y title
                        .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
                        .SetTooltip(new Tooltip
                        {
                            Enabled = true,
                            Formatter = @"function() { return '<b>'+ this.series.name +'</b><br/>'+ this.x +': '+ this.y; }"
                        })
                        .SetPlotOptions(new PlotOptions
                        {
                            Line = new PlotOptionsLine
                            {
                                DataLabels = new PlotOptionsLineDataLabels
                                {
                                    Enabled = true
                                },
                                EnableMouseTracking = true
                            }
                        })
                //load the Y values 
                        .SetSeries(new[]
                    {
                        new Series {Name = "Projects", Data = new Data(yCOCounts),Color = System.Drawing.Color.Red},
                            //you can add more y data to create a second line
                            // new Series { Name = "Other Name", Data = new Data(OtherData) }
                    });

            return View(gr);
        }

        //
        // GET: /ModReport/Home/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModReport/Home/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModReport/Home/Create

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
        // GET: /ModReport/Home/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/Home/Edit/5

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
        // GET: /ModReport/Home/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/Home/Delete/5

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
