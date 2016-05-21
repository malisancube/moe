using Aims.Areas.ModReport.ViewModels;
using Aims.Models;
using DotNet.Highcharts;
using DotNet.Highcharts.Enums;
using DotNet.Highcharts.Helpers;
using DotNet.Highcharts.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using Aims.Web.Controllers;

namespace Aims.Areas.ModReport.Controllers
{
    public class ProposalReportController : AimsController
    {
        //
        // GET: /ModReport/ProposalReport/
        AimsDataContext db = new AimsDataContext();

        public ActionResult Index(Guid? fincancialYearId)
        {
            ProposalReport pr = new ProposalReport();

            if (fincancialYearId != null)
            {
                pr.financialYear = db.FinancialYears.Find(fincancialYearId);
            }
            else
            {
                pr.financialYear = pr.getCurrentFinancialYear();
            }
            return View(pr);
        }

        public ActionResult ProposalDashboard()
        {
            ProposalReport pr = new ProposalReport();
            ReportUtils rp = new ReportUtils();
            Guid fy = rp.getCurrentFinancialYear().Id;
 
            pr.ProposalsBySDList = pr.getProposalsBySDList().OrderBy(s => s.itemName).ToList();
            pr.ProposalsBySuccessRate = pr.getProposalsSuccessRate().OrderBy(s => s.itemName).ToList();
            pr.ProposalsByDonorList = pr.getProposalsByDonorList().OrderBy(s => s.itemName).ToList();
            pr.SupportOfficeProposalCount = pr.getSupportOfficeProposalCount().OrderBy(s => s.itemName).ToList();
            pr.countryOfficesProposalCount = pr.getProposalByImplementingOffice().OrderBy(s => s.itemName).ToList();

            ViewBag.CurrentYear = rp.getCurrentFinancialYear().financialYearName;

            //Proposal by Strategic Directions list
            var xPSD = pr.ProposalsBySDList.Select(i => i.itemName).ToArray();
            var yPSDCounts = pr.ProposalsBySDList.Select(i => new object[] { i.itemNumber }).ToArray();

            //instanciate an object of the Highcharts type
            pr.ProposalsBySDListChart = new Highcharts("PSDchart")
                //define the type of chart 
                        .InitChart(new Chart { DefaultSeriesType = ChartTypes.Bar })
                //overall Title of the chart 
                        .SetTitle(new Title { Text = "Proposals by Strategid Directions" })
                //small label below the main Title
                        .SetSubtitle(new Subtitle { Text = "Strategid Directions" })
                //load the X values
                        .SetXAxis(new XAxis { Categories = xPSD })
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
                        new Series {Name = "Proposals", Data = new Data(yPSDCounts),Color = System.Drawing.Color.Red},
                            //you can add more y data to create a second line
                            // new Series { Name = "Other Name", Data = new Data(OtherData) }
                    });

            //Proposal by successrate
            var xSR = pr.ProposalsBySuccessRate.Select(i => i.itemName).ToArray();
            var ySRCounts = pr.ProposalsBySuccessRate.Select(i => new object[] { i.itemNumber }).ToArray();

            //instanciate an object of the Highcharts type
            pr.ProposalsBySuccessRateChart = new Highcharts("SRchart")
                //define the type of chart 
                        .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
                //overall Title of the chart 
                        .SetTitle(new Title { Text = "Proposal by Success Rate" + pr.getAllProposalsInCurrentFinancialYear().Count().ToString() })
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

            
            //Proposal by donors

            var xpd = pr.ProposalsByDonorList.Select(i => i.itemName).ToArray();
            var ypdCounts = pr.ProposalsByDonorList.Select(i => new object[] { i.itemNumber }).ToArray();

            //instanciate an object of the Highcharts type
            pr.ProposalsByDonorListChart = new Highcharts("PDchart")
                //define the type of chart 
                        .InitChart(new Chart { DefaultSeriesType = ChartTypes.Bar })
                //overall Title of the chart 
                        .SetTitle(new Title { Text = "Proposal to Donors: (" + pr.getAllDonors(fy).Count().ToString() + " for " + pr.getCurrentFinancialYear().financialYearName.ToString() + ")" })
                //small label below the main Title
                        .SetSubtitle(new Subtitle { Text = "Donors" })
                //load the X values
                        .SetXAxis(new XAxis { Title = new XAxisTitle { Text = "Donors" }, Categories = xpd })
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
                        new Series {Name = "Proposals", Data = new Data(ypdCounts),Color = System.Drawing.Color.Red},
                            //you can add more y data to create a second line
                            // new Series { Name = "Other Name", Data = new Data(OtherData) }
                    });




















            //Proposal by supporting offices
            var xSO = pr.SupportOfficeProposalCount.Select(i => i.itemName).ToArray();
            var ySOCounts = pr.SupportOfficeProposalCount.Select(i => new object[] { i.itemNumber }).ToArray();

            //instanciate an object of the Highcharts type
            pr.SupportOfficeProposalCountChart = new Highcharts("SOchart")
                //define the type of chart 
                        .InitChart(new Chart { DefaultSeriesType = ChartTypes.Bar })
                //overall Title of the chart 
                        .SetTitle(new Title { Text = "Proposal by Supporting Office" })
                //small label below the main Title
                        .SetSubtitle(new Subtitle { Text = "Supporting Office" })
                //load the X values
                        .SetXAxis(new XAxis { Categories = xSO })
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
                        new Series {Name = "Proposals", Data = new Data(ySOCounts),Color = System.Drawing.Color.Red},
                            //you can add more y data to create a second line
                            // new Series { Name = "Other Name", Data = new Data(OtherData) }
                    });

            //Proposal by implimenting offices
            var xIO = pr.countryOfficesProposalCount.Select(i => i.itemName).ToArray();
            var yIOCounts = pr.countryOfficesProposalCount.Select(i => new object[] { i.itemNumber }).ToArray();

            //instanciate an object of the Highcharts type
            pr.countryOfficesProposalCountChart = new Highcharts("IOchart")
                //define the type of chart 
                        .InitChart(new Chart { DefaultSeriesType = ChartTypes.Bar })
                //overall Title of the chart 
                        .SetTitle(new Title { Text = "Proposal by Implementing Office" })
                //small label below the main Title
                        .SetSubtitle(new Subtitle { Text = "Implementing Office" })
                //load the X values
                        .SetXAxis(new XAxis { Categories = xIO })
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
                        new Series {Name = "Proposals", Data = new Data(yIOCounts),Color = System.Drawing.Color.Red},
                            //you can add more y data to create a second line
                            // new Series { Name = "Other Name", Data = new Data(OtherData) }
                    });

            return View(pr);
        }

        //
        // GET: /ModReport/ProposalReport/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /ModReport/ProposalReport/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ModReport/ProposalReport/Create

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
        // GET: /ModReport/ProposalReport/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/ProposalReport/Edit/5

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
        // GET: /ModReport/ProposalReport/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /ModReport/ProposalReport/Delete/5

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
