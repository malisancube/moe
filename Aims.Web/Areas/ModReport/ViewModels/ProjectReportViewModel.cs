using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DotNet.Highcharts;
using DotNet.Highcharts.Enums;
using DotNet.Highcharts.Helpers;
using DotNet.Highcharts.Options;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModDonor.Models;
using Aims.Areas.ModLocation.Models;
using Aims.Areas.ModReport.Models;
using Aims.Areas.ModAmrefOffice.Models;
using Aims.Models;


namespace Aims.Areas.ModReport.ViewModels
{
    public class ProjectReportViewModel
    {
        private AimsDataContext db = new AimsDataContext();




        public List<ItemCount> projectByDonors { get; set; }

        public List<ItemCount> projectByImplementingOffices { get; set; }

        public List<ItemCount> projectBySupportingOffices { get; set; }

        public List<ItemCount> projectByStrategicDirections { get; set; }

        public List<ItemCount> projectByHealthSystemBlocks { get; set; }

        //public List<ItemCount> projectByProjectCountries { get; set; }

        public Highcharts projectImplementingOfficesChart { get; set; }

        public Highcharts projectSupportingOfficesChart { get; set; }

        public Highcharts projectStrategicDirectionsChart { get; set; }

        public Highcharts projectHealthSystemBlocksChart { get; set; }

        //public Highcharts projectCountriesChart { get; set; }

        public Highcharts projectDonorsChart { get; set; }



        public List<ItemCount> getProjectByDonors(Guid financialYearId)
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

            return ic;
        }

        public List<ItemCount> getProjectByImplementingOffices(Guid financialYearId)
        {
            FinancialYear fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            List<AmrefOffice> ao = new List<AmrefOffice>();
            List<ItemCount> ic = new List<ItemCount>();
            ao = (from io in db.ProjectImplementingOffices where DateTime.Compare(io.Projects.endDate, fy.endDate) >= 0 select io.AmrefOffices).Distinct().ToList();
            ao.Distinct();

            foreach (var item in ao)
            {
                ItemCount i = new ItemCount();
                i.itemName = item.amrefOfficeName;
                i.itemNumber = (from a in db.ProjectImplementingOffices where a.amrefOfficeId.Equals(item.Id) select a).Count();
                i.statusNumber = (from s in db.ProjectImplementingOffices where s.amrefOfficeId.Equals(item.Id) && s.Projects.projectStatuses.projectStatusName.Equals("Active") select s.Projects).Count();

                ic.Add(i);

            }
            return ic;
        }

        public List<ItemCount> getProjectBySupportingOffices(Guid financialYearId)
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

            return ic;
        }

        public List<ItemCount> getProjectByStrategicDirections(Guid financialYearId)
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


            return ic;
        }

        public List<ItemCount> getProjectByHealthSystemBlocks(Guid financialYearId)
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

            return ic;
        }

        //public List<ItemCount> getProjectByProjectCountries(Guid financialYearId)
        //{
        //    FinancialYear fy = new FinancialYear();
        //    fy = db.FinancialYears.Find(financialYearId);
        //    List<ProjectCountry> prc = new List<ProjectCountry>();
        //    List<Country> coun = new List<Country>();
        //    List<ItemCount> ic = new List<ItemCount>();
        //    coun = (from pc in db.ProjectCountries where DateTime.Compare(pc.Projects.endDate, fy.endDate) >= 0 select pc.Countrys).Distinct().ToList();

        //    foreach (var item in prc)
        //    {
        //        ItemCount i = new ItemCount();
        //        i.itemName = item.Countrys.countryName;
        //        i.itemNumber = (from a in db.ProjectCountries where a.Id.Equals(item.Id) select a).Count();
        //        i.statusNumber = (from s in db.ProjectCountries where s.Id.Equals(item.Id) && s.Projects.projectStatuses.projectStatusName.Equals("Active") select s.Projects).Count();

        //        ic.Add(i);

        //    }

        //    return ic;
        //}


        public Highcharts getProjectImplementingOfficesChart(Guid financialYearId)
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
            var yProjects = ic.Select(i => new object[] { i.itemNumber }).ToArray();

            var chart = new Highcharts("chart_io")
                  .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
                  .SetTitle(new Title { Text = "Projects By Implementing Offices" })
                  .SetXAxis(new XAxis { Categories = xOffices })
                  .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
                  .SetExporting(new Exporting
                      {
                          Enabled = true,
                          ChartOptions = new { Title = new { text = "Project Implementing Offices" } }
                      })
                  .SetSeries(new[]
                    {
                        new Series {Name = "Number", Data = new Data(yProjects)}
                    });

            return chart;
        }

        public Highcharts getProjectSupportingOfficesChart(Guid financialYearId)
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

            var chart = new Highcharts("chart_so")
                  .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
                  .SetTitle(new Title { Text = "Projects By Supporting Offices" })
                  .SetXAxis(new XAxis { Categories = xOffices })
                  .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
                  .SetExporting(new Exporting
                  {
                      Enabled = true,
                      ChartOptions = new { Title = new { text = "Project Supporting Offices" } }
                  })
                  .SetSeries(new[]
                    {
                        new Series {Name = "Number", Data = new Data(yProjects)}
                    });

            return chart;
        }

        public Highcharts getProjectStrategicDirectionsChart(Guid financialYearId)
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

            var chart = new Highcharts("chart_sd")
                  .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
                  .SetTitle(new Title { Text = "Projects By Strategic Directions" })
                  .SetXAxis(new XAxis { Categories = xOffices })
                  .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
                  .SetSeries(new[]
                    {
                        new Series {Name = "Number", Data = new Data(yProjects)}
                    });

            return chart;
        }

        public Highcharts getProjectHealthSystemBlocksChart(Guid financialYearId)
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

            var chart = new Highcharts("chart_hsb")
                  .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
                  .SetTitle(new Title { Text = "Projects By Health System Blocks" })
                  .SetXAxis(new XAxis { Categories = xOffices })
                  .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
                  .SetSeries(new[]
                    {
                        new Series {Name = "Number", Data = new Data(yProjects)}
                    });

            return chart;
        }

        //public Highcharts getProjectCountriesChart(Guid financialYearId)
        //{
        //    FinancialYear fy = new FinancialYear();
        //    fy = db.FinancialYears.Find(financialYearId);
        //    List<ProjectCountry> prc = new List<ProjectCountry>();
        //    List<Country> coun = new List<Country>();
        //    List<ItemCount> ic = new List<ItemCount>();
        //    coun = (from pc in db.ProjectCountries where DateTime.Compare(pc.Projects.endDate, fy.endDate) >= 0 select pc.Countrys).Distinct().ToList();

        //    foreach (var item in prc)
        //    {
        //        ItemCount i = new ItemCount();
        //        i.itemName = item.Countrys.countryName;
        //        i.itemNumber = (from a in db.ProjectCountries where a.Id.Equals(item.Id) select a).Count();
        //        i.statusNumber = (from s in db.ProjectCountries where s.Id.Equals(item.Id) && s.Projects.projectStatuses.projectStatusName.Equals("Active") select s.Projects).Count();

        //        ic.Add(i);

        //    }

        //    var xOffices = prc.Select(i => i.Countrys.countryName).ToArray();
        //    var yProjects = ic.Select(i => new object[] { i.itemNumber }).ToArray();

        //    var chart = new Highcharts("chart_pc")
        //          .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
        //          .SetTitle(new Title { Text = "Projects By Beneficiary Countries" })
        //          .SetXAxis(new XAxis { Categories = xOffices })
        //          .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
        //          .SetSeries(new[]
        //            {
        //                new Series {Name = "Number", Data = new Data(yProjects)}
        //            });

        //    return chart;
        //}

        public Highcharts getProjectDonorsChart(Guid financialYearId)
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

            var chart = new Highcharts("chart_pd")
                  .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
                  .SetTitle(new Title { Text = "Projects By Donors" })
                  .SetXAxis(new XAxis { Categories = xOffices })
                  .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Projects" } })
                  .SetSeries(new[]
                    {
                        new Series {Name = "Number", Data = new Data(yProjects)}
                    });

            return chart;
        }
    }
}