namespace Aims.Areas.ModReport.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Aims.Models;
    using DotNet.Highcharts;
    using DotNet.Highcharts.Enums;
    using DotNet.Highcharts.Helpers;
    using DotNet.Highcharts.Options;
    using ModAmrefOffice.Models;
    using ModBusinessPlan.Models;
    using ModDonor.Models;
    using Models;
    using ModProject.Models;

    public class ProjectReportViewModel
    {
        private readonly AimsDataContext db = new AimsDataContext();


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

            return ic;
        }

        public List<ItemCount> getProjectByImplementingOffices(Guid financialYearId)
        {
            var fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            var ao = new List<AmrefOffice>();
            var ic = new List<ItemCount>();
            ao = (from io in db.ProjectImplementingOffices
                where DateTime.Compare(io.Projects.endDate, fy.endDate) >= 0
                select io.AmrefOffices).Distinct().ToList();
            ao.Distinct();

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
            return ic;
        }

        public List<ItemCount> getProjectBySupportingOffices(Guid financialYearId)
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

            return ic;
        }

        public List<ItemCount> getProjectByStrategicDirections(Guid financialYearId)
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


            return ic;
        }

        public List<ItemCount> getProjectByHealthSystemBlocks(Guid financialYearId)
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
        //        i.itemNumber = (from a in db.ProjectCountries where a.countryId.Equals(item.countryId) select a).Count();
        //        i.statusNumber = (from s in db.ProjectCountries where s.countryId.Equals(item.countryId) && s.Projects.projectStatuses.projectStatusName.Equals("Active") select s.Projects).Count();

        //        ic.Add(i);

        //    }

        //    return ic;
        //}


        public Highcharts getProjectImplementingOfficesChart(Guid financialYearId)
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

            var chart = new Highcharts("chart_io")
                .InitChart(new Chart {DefaultSeriesType = ChartTypes.Column})
                .SetTitle(new Title {Text = "Projects By Implementing Offices"})
                .SetXAxis(new XAxis {Categories = xOffices})
                .SetYAxis(new YAxis {Title = new YAxisTitle {Text = "Number of Projects"}})
                .SetExporting(new Exporting
                {
                    Enabled = true,
                    ChartOptions = new {Title = new {text = "Project Implementing Offices"}}
                })
                .SetSeries(new[]
                {
                    new Series {Name = "Number", Data = new Data(yProjects)}
                });

            return chart;
        }

        public Highcharts getProjectSupportingOfficesChart(Guid financialYearId)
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

            var chart = new Highcharts("chart_so")
                .InitChart(new Chart {DefaultSeriesType = ChartTypes.Column})
                .SetTitle(new Title {Text = "Projects By Supporting Offices"})
                .SetXAxis(new XAxis {Categories = xOffices})
                .SetYAxis(new YAxis {Title = new YAxisTitle {Text = "Number of Projects"}})
                .SetExporting(new Exporting
                {
                    Enabled = true,
                    ChartOptions = new {Title = new {text = "Project Supporting Offices"}}
                })
                .SetSeries(new[]
                {
                    new Series {Name = "Number", Data = new Data(yProjects)}
                });

            return chart;
        }

        public Highcharts getProjectStrategicDirectionsChart(Guid financialYearId)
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

            var chart = new Highcharts("chart_sd")
                .InitChart(new Chart {DefaultSeriesType = ChartTypes.Column})
                .SetTitle(new Title {Text = "Projects By Strategic Directions"})
                .SetXAxis(new XAxis {Categories = xOffices})
                .SetYAxis(new YAxis {Title = new YAxisTitle {Text = "Number of Projects"}})
                .SetSeries(new[]
                {
                    new Series {Name = "Number", Data = new Data(yProjects)}
                });

            return chart;
        }

        public Highcharts getProjectHealthSystemBlocksChart(Guid financialYearId)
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

            var chart = new Highcharts("chart_hsb")
                .InitChart(new Chart {DefaultSeriesType = ChartTypes.Column})
                .SetTitle(new Title {Text = "Projects By Health System Blocks"})
                .SetXAxis(new XAxis {Categories = xOffices})
                .SetYAxis(new YAxis {Title = new YAxisTitle {Text = "Number of Projects"}})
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
        //        i.itemNumber = (from a in db.ProjectCountries where a.countryId.Equals(item.countryId) select a).Count();
        //        i.statusNumber = (from s in db.ProjectCountries where s.countryId.Equals(item.countryId) && s.Projects.projectStatuses.projectStatusName.Equals("Active") select s.Projects).Count();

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

            var chart = new Highcharts("chart_pd")
                .InitChart(new Chart {DefaultSeriesType = ChartTypes.Column})
                .SetTitle(new Title {Text = "Projects By Donors"})
                .SetXAxis(new XAxis {Categories = xOffices})
                .SetYAxis(new YAxis {Title = new YAxisTitle {Text = "Number of Projects"}})
                .SetSeries(new[]
                {
                    new Series {Name = "Number", Data = new Data(yProjects)}
                });

            return chart;
        }
    }
}