namespace Aims.Areas.ModReport.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Aims.Models;
    using ModBusinessPlan.Models;
    using Models;
    using ModIndicator.Models;
    using ModMonitoring.Models.Actuals;
    using ModProject.Models;
    using Projects;

    public class CountryofficeProgrammeReport : ProgrammeUtils
    {
        private readonly AimsDataContext db = new AimsDataContext();

        public ProjectProfileReport projectProfileReport = new ProjectProfileReport();

        public List<Project> getOpenProjectsInCurrentFinancialYear(Guid financialYearId, Guid officeId)
        {
            var projects = new List<Project>();
            var fy = db.FinancialYears.Find(financialYearId);
            projects = (from p in db.ProjectImplementingOffices
                where (p.Projects.endDate.Year - fy.endDate.Year) >= 0 && p.amrefOfficeId.Equals(officeId)
                select p.Projects).ToList();
            return projects;
        }

        public List<Project> getOpenProjectsInPreviousFinancialYear(Guid financialYearId, Guid officeId)
        {
            var projects = new List<Project>();
            var fy = getPreviousFinancialYear(financialYearId);
            projects = (from p in db.ProjectImplementingOffices
                where (p.Projects.endDate.Year - fy.endDate.Year) >= 0 && p.amrefOfficeId.Equals(officeId)
                select p.Projects).ToList();
            return projects;
        }

        public ItemCount CurrentOpenProjects(Guid financialYearId, Guid officeId)
        {
            var projectCount = new ItemCount();
            var fy = db.FinancialYears.Find(financialYearId);
            var openProjects = new List<Project>();
            openProjects = (from p in db.ProjectImplementingOffices
                where (p.Projects.endDate.Year - fy.endDate.Year) >= 0 && p.amrefOfficeId.Equals(officeId)
                select p.Projects).ToList();

            projectCount.itemName = fy.financialYearName;
            projectCount.itemNumber = openProjects.Count();

            return projectCount;
        }

        public ItemCount PreviousOpenProjects(Guid financialYearId, Guid officeId)
        {
            var projectCount = new ItemCount();
            var fy = db.FinancialYears.Find(financialYearId);
            var prevYear = new FinancialYear();
            prevYear = getPreviousFinancialYear(financialYearId);

            var openProjects = new List<Project>();
            openProjects = (from p in db.ProjectImplementingOffices
                where (p.Projects.endDate.Year - prevYear.endDate.Year) >= 0 && p.amrefOfficeId.Equals(officeId)
                select p.Projects).ToList();

            projectCount.itemName = prevYear.financialYearName;
            projectCount.itemNumber = openProjects.Count();

            return projectCount;
        }

        public ItemCount projectStartedInCurrentFy(Guid financialYearId, Guid officeId)
        {
            var projectCount = new ItemCount();
            var fy = db.FinancialYears.Find(financialYearId);
            var openProjects = new List<Project>();
            var allProjects = new List<Project>();
            allProjects =
                (from p in db.ProjectImplementingOffices where p.amrefOfficeId.Equals(officeId) select p.Projects)
                    .ToList();
            foreach (var item in allProjects)
            {
                if (projectStartsWithinFinancialYear(item.Id, fy.fincancialYearId))
                {
                    openProjects.Add(item);
                }
            }
            projectCount.itemName = fy.financialYearName;
            projectCount.itemNumber = openProjects.Count();

            return projectCount;
        }

        public ItemCount projectEndedInCurrentFy(Guid financialYearId, Guid officeId)
        {
            var projectCount = new ItemCount();
            var fy = db.FinancialYears.Find(financialYearId);
            var openProjects = new List<Project>();
            var allProjects = new List<Project>();
            allProjects =
                (from p in db.ProjectImplementingOffices where p.amrefOfficeId.Equals(officeId) select p.Projects)
                    .ToList();
            foreach (var item in allProjects)
            {
                if (projectEndsWithinFinancialYear(item.Id, fy.fincancialYearId))
                {
                    if (!openProjects.Contains(item))
                    {
                        openProjects.Add(item);
                    }
                }
            }
            projectCount.itemName = fy.financialYearName;
            projectCount.itemNumber = openProjects.Count();

            return projectCount;
        }

        public ItemCount projectStartedInPreviousFy(Guid financialYearId, Guid officeId)
        {
            var projectCount = new ItemCount();
            var fy = getPreviousFinancialYear(financialYearId);
            var openProjects = new List<Project>();
            var allProjects = new List<Project>();
            allProjects =
                (from p in db.ProjectImplementingOffices where p.amrefOfficeId.Equals(officeId) select p.Projects)
                    .ToList();
            foreach (var item in allProjects)
            {
                if (projectStartsWithinFinancialYear(item.Id, fy.fincancialYearId))
                {
                    openProjects.Add(item);
                }
            }
            projectCount.itemName = fy.financialYearName;
            projectCount.itemNumber = openProjects.Count();

            return projectCount;
        }


        public ItemCount projectEndedInPreviousFy(Guid financialYearId, Guid officeId)
        {
            var projectCount = new ItemCount();
            var fy = getPreviousFinancialYear(financialYearId);
            var openProjects = new List<Project>();
            var allProjects = new List<Project>();

            allProjects =
                (from p in db.ProjectImplementingOffices where p.amrefOfficeId.Equals(officeId) select p.Projects)
                    .ToList();
            foreach (var item in allProjects)
            {
                if (projectEndsWithinFinancialYear(item.Id, fy.fincancialYearId))
                {
                    if (!openProjects.Contains(item))
                    {
                        openProjects.Add(item);
                    }
                }
            }
            projectCount.itemName = fy.financialYearName;
            projectCount.itemNumber = openProjects.Count();

            return projectCount;
        }

        public ItemCount OpenProjectsInSD(Guid strategicDirectionId, Guid financialYearId, Guid officeId)
        {
            var sdirection = new StrategicDirection();
            var projectSd = new List<Project>();
            var openProjects = new List<Project>();
            var allProjects = new List<Project>();
            var ic = new ItemCount();
            sdirection = db.StrategicDirections.Find(strategicDirectionId);
            openProjects = getOpenProjectsInCurrentFinancialYear(financialYearId, officeId);
            var allSDProjects = new List<Project>();
            var allHsbProjects = new List<Project>();
            allSDProjects =
                (from sd in db.projectStrategicDirections
                    where sd.strategicDirectionId.Equals(strategicDirectionId)
                    select sd.Project).ToList();
            foreach (var item in allSDProjects)
            {
                if (openProjects.Contains(item))
                {
                    projectSd.Add(item);
                }
            }

            allProjects.AddRange(projectSd);
            allProjects.Distinct();

            ic.itemName = sdirection.strategicDirectionName;
            ic.itemNumber = allProjects.Count();

            return ic;
        }

        public ItemCount openProjectsInHsb(Guid healthSystemBlockId, Guid financialYearId, Guid officeId)
        {
            var hsblock = new HealthSystemBlock();
            var projectHsb = new List<Project>();
            var openProjects = new List<Project>();
            var allProjects = new List<Project>();
            var ic = new ItemCount();
            hsblock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            openProjects = getOpenProjectsInCurrentFinancialYear(financialYearId, officeId);
            var allHsbProjects = new List<Project>();
            allHsbProjects =
                (from hsb in db.ProjectHeathSystemBlocks
                    where hsb.healthSystemBlockId.Equals(healthSystemBlockId)
                    select hsb.Project).ToList();

            foreach (var item in allHsbProjects)
            {
                if (openProjects.Contains(item))
                {
                    projectHsb.Add(item);
                }
            }
            allProjects.AddRange(projectHsb);
            allProjects.Distinct();

            ic.itemName = hsblock.healthSystemBlockName;
            ic.itemNumber = allProjects.Count();

            return ic;
        }

        public ItemCount projectsInSandHsb(Guid strategicDirectionId, Guid healthSystemBlockId, Guid financialYearId,
            Guid officeId)
        {
            var sdirection = new StrategicDirection();
            var hsblock = new HealthSystemBlock();
            var projectSd = new List<Project>();
            var projectHsb = new List<Project>();
            var openProjects = new List<Project>();
            var allProjects = new List<Project>();
            var ic = new ItemCount();
            sdirection = db.StrategicDirections.Find(strategicDirectionId);
            hsblock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            openProjects = getOpenProjectsInCurrentFinancialYear(financialYearId, officeId);
            var allSDProjects = new List<Project>();
            var allHsbProjects = new List<Project>();
            allSDProjects =
                (from sd in db.projectStrategicDirections
                    where sd.strategicDirectionId.Equals(strategicDirectionId)
                    select sd.Project).ToList();
            allHsbProjects =
                (from hsb in db.ProjectHeathSystemBlocks
                    where hsb.healthSystemBlockId.Equals(healthSystemBlockId)
                    select hsb.Project).ToList();
            foreach (var item in allSDProjects)
            {
                if (openProjects.Contains(item))
                {
                    projectSd.Add(item);
                }
            }

            foreach (var item in allHsbProjects)
            {
                if (openProjects.Contains(item))
                {
                    projectHsb.Add(item);
                }
            }
            allProjects.AddRange(projectSd);
            allProjects.AddRange(projectHsb);
            allProjects.Distinct();

            ic.itemName = sdirection.strategicDirectionName + hsblock.healthSystemBlockName;
            ic.itemNumber = allProjects.Count();

            return ic;
        }

        public List<Project> ListopenProjectsBySdandHsb(Guid strategicDirectionId, Guid healthSystemBlockId,
            Guid financialYearId, Guid officeId)
        {
            var sdirection = new StrategicDirection();
            var hsblock = new HealthSystemBlock();
            var projectSd = new List<Project>();
            var projectHsb = new List<Project>();
            var openProjects = new List<Project>();
            var allProjects = new List<Project>();
            var ic = new ItemCount();
            sdirection = db.StrategicDirections.Find(strategicDirectionId);
            hsblock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            openProjects = getOpenProjectsInCurrentFinancialYear(financialYearId, officeId);
            var allSDProjects = new List<Project>();
            var allHsbProjects = new List<Project>();
            allSDProjects =
                (from sd in db.projectStrategicDirections
                    where sd.strategicDirectionId.Equals(strategicDirectionId)
                    select sd.Project).ToList();
            allHsbProjects =
                (from hsb in db.ProjectHeathSystemBlocks
                    where hsb.healthSystemBlockId.Equals(healthSystemBlockId)
                    select hsb.Project).ToList();
            foreach (var item in allSDProjects)
            {
                if (openProjects.Contains(item) && allHsbProjects.Contains(item))
                {
                    projectSd.Add(item);
                }
            }

            foreach (var item in allHsbProjects)
            {
                if (openProjects.Contains(item) && allSDProjects.Contains(item))
                {
                    projectHsb.Add(item);
                }
            }
            allProjects.AddRange(projectSd);
            allProjects.AddRange(projectHsb);
            allProjects.Distinct();

            return allProjects;
        }

        public List<Project> ListopenProjectsBySd(Guid strategicDirectionId, Guid financialYearId, Guid officeId)
        {
            var sdirection = new StrategicDirection();
            var projectSd = new List<Project>();
            var openProjects = new List<Project>();
            var ic = new ItemCount();
            sdirection = db.StrategicDirections.Find(strategicDirectionId);
            openProjects = getOpenProjectsInCurrentFinancialYear(financialYearId, officeId);
            var allSDProjects = new List<Project>();
            allSDProjects =
                (from sd in db.projectStrategicDirections
                    where sd.strategicDirectionId.Equals(strategicDirectionId)
                    select sd.Project).ToList();
            foreach (var item in allSDProjects)
            {
                if (openProjects.Contains(item))
                {
                    projectSd.Add(item);
                }
            }

            projectSd.Distinct();

            return projectSd;
        }

        public List<Project> ListopenProjectsByHsb(Guid healthSystemBlockId, Guid financialYearId, Guid officeId)
        {
            var hsblock = new HealthSystemBlock();
            var projectHsb = new List<Project>();
            var openProjects = new List<Project>();
            hsblock = db.HealthSystemBlocks.Find(healthSystemBlockId);
            openProjects = getOpenProjectsInCurrentFinancialYear(financialYearId, officeId);
            var allHsbProjects = new List<Project>();
            allHsbProjects =
                (from hsb in db.ProjectHeathSystemBlocks
                    where hsb.healthSystemBlockId.Equals(healthSystemBlockId)
                    select hsb.Project).ToList();

            foreach (var item in allHsbProjects)
            {
                if (openProjects.Contains(item))
                {
                    projectHsb.Add(item);
                }
            }
            projectHsb.Distinct();

            return projectHsb;
        }

        public List<Project> ListprojectStartedInCurrentFy(Guid financialYearId, Guid officeId)
        {
            var fy = db.FinancialYears.Find(financialYearId);
            var openProjects = new List<Project>();
            var allProjects = new List<Project>();
            allProjects =
                (from p in db.ProjectImplementingOffices where p.amrefOfficeId.Equals(officeId) select p.Projects)
                    .ToList();
            foreach (var item in allProjects)
            {
                if (projectStartsWithinFinancialYear(item.Id, fy.fincancialYearId))
                {
                    openProjects.Add(item);
                }
            }


            return openProjects;
        }

        public List<Project> ListprojectEndedInCurrentFy(Guid financialYearId, Guid officeId)
        {
            var fy = db.FinancialYears.Find(financialYearId);
            var openProjects = new List<Project>();
            var allProjects = new List<Project>();
            allProjects =
                (from p in db.ProjectImplementingOffices where p.amrefOfficeId.Equals(officeId) select p.Projects)
                    .ToList();
            foreach (var item in allProjects)
            {
                if (projectEndsWithinFinancialYear(item.Id, fy.fincancialYearId))
                {
                    if (!openProjects.Contains(item))
                    {
                        openProjects.Add(item);
                    }
                }
            }

            return openProjects;
        }

        public List<Project> ListprojectStartedInPreviousFy(Guid financialYearId, Guid officeId)
        {
            var fy = getPreviousFinancialYear(financialYearId);
            var openProjects = new List<Project>();
            var allProjects = new List<Project>();
            allProjects =
                (from p in db.ProjectImplementingOffices where p.amrefOfficeId.Equals(officeId) select p.Projects)
                    .ToList();
            foreach (var item in allProjects)
            {
                if (projectStartsWithinFinancialYear(item.Id, fy.fincancialYearId))
                {
                    openProjects.Add(item);
                }
            }
            return openProjects;
        }

        public List<Project> ListprojectsEndedInPreviousFy(Guid financialYearId, Guid officeId)
        {
            var fy = getPreviousFinancialYear(financialYearId);
            var openProjects = new List<Project>();
            var allProjects = new List<Project>();

            allProjects =
                (from p in db.ProjectImplementingOffices where p.amrefOfficeId.Equals(officeId) select p.Projects)
                    .ToList();
            foreach (var item in allProjects)
            {
                if (projectEndsWithinFinancialYear(item.Id, fy.fincancialYearId))
                {
                    if (!openProjects.Contains(item))
                    {
                        openProjects.Add(item);
                    }
                }
            }
            return openProjects;
        }

        public List<Indicator> globalIndicators()
        {
            var indicators = new List<Indicator>();
            indicators = db.Indicators.Where(i => i.globalUse == true).ToList();
            return indicators;
        }

        public List<ItemCount> globalIndicatorValues(Guid indicatorId, Guid financialYearId, Guid officeId)
        {
            var fy = new FinancialYear();
            fy = db.FinancialYears.Find(financialYearId);
            var monthlyActual = new List<MonthlyActual>();
            var countryMonthlyActual = new List<MonthlyActual>();
            var allCountryProjects = new List<Project>();
            allCountryProjects = getOpenProjectsInCurrentFinancialYear(financialYearId, officeId);
            monthlyActual = (from ma in db.MonthlyActuals
                where
                    ma.IndicatorDisaggregators.Indicators.indicatorId.Equals(indicatorId) &&
                    ma.financialYearId.Equals(fy.fincancialYearId)
                select ma).ToList();

            foreach (var item in monthlyActual)
            {
                if (allCountryProjects.Contains(item.Projects))
                {
                    countryMonthlyActual.Add(item);
                }
            }

            List<string> disaggregators =
                countryMonthlyActual.Select(c => c.IndicatorDisaggregators.Disaggregators.disaggregatorDescription)
                    .Distinct()
                    .ToList();
            var indicatorValues = new List<ItemCount>();
            foreach (var item in disaggregators)
            {
                var ic = new ItemCount();
                ic.itemName = item;
                indicatorValues.Add(ic);
            }

            foreach (var item in countryMonthlyActual)
            {
                foreach (var disaggregator in item.IndicatorDisaggregators.Disaggregators.disaggregatorDescription)
                {
                    foreach (var val in indicatorValues)
                    {
                        if (val.itemName.Equals(disaggregators))
                        {
                            val.itemNumber += item.Indicatorvalue.Value;
                        }
                    }
                }
            }

            return indicatorValues;
        }


        public List<Project> openProjects(Guid financialYearId, Guid officeId)
        {
            var projectCount = new ItemCount();
            var fy = db.FinancialYears.Find(financialYearId);
            var openProjects = new List<Project>();
            openProjects = (from p in db.ProjectImplementingOffices
                where (p.Projects.endDate.Year - fy.endDate.Year) >= 0 && p.amrefOfficeId.Equals(officeId)
                select p.Projects).ToList();
            return openProjects;
        }

        public List<Project> projectStartedInFinancialYear(Guid financialYearId, Guid officeId)
        {
            var projectCount = new ItemCount();
            var fy = db.FinancialYears.Find(financialYearId);
            var openProjects = new List<Project>();
            var allProjects = new List<Project>();
            allProjects =
                (from p in db.ProjectImplementingOffices where p.amrefOfficeId.Equals(officeId) select p.Projects)
                    .ToList();
            foreach (var item in allProjects)
            {
                if (projectStartsWithinFinancialYear(item.Id, fy.fincancialYearId))
                {
                    openProjects.Add(item);
                }
            }

            return openProjects;
        }

        public List<Project> projectsEndedInFinancialYear(Guid financialYearId, Guid officeId)
        {
            var projectCount = new ItemCount();
            var fy = db.FinancialYears.Find(financialYearId);
            var openProjects = new List<Project>();
            var allProjects = new List<Project>();
            allProjects =
                (from p in db.ProjectImplementingOffices where p.amrefOfficeId.Equals(officeId) select p.Projects)
                    .ToList();
            foreach (var item in allProjects)
            {
                if (projectEndsWithinFinancialYear(item.Id, fy.fincancialYearId))
                {
                    if (!openProjects.Contains(item))
                    {
                        openProjects.Add(item);
                    }
                }
            }
            return openProjects;
        }


        public ItemCount projectBudgetPerFinancialYear(Guid financialYearId, Guid officeId)
        {
            var fy = new FinancialYear();
            var ic = new ItemCount();
            var openProjectPerFinancialYear = new List<Project>();
            var currency = new List<string>();
            openProjectPerFinancialYear = openProjects(financialYearId, officeId);

            foreach (var item in openProjectPerFinancialYear)
            {
                if (!currency.Contains(item.currencyType))
                {
                    currency.Add(item.currencyType);
                }
            }

            foreach (var item in currency)
            {
                var ca = new CurrencyAmount();
                ca.currencyType = item;
                ca.amount = openProjectPerFinancialYear.Where(p => p.currencyType.Equals(item)).Sum(p => p.totalBudget);
                ic.budget.Add(ca);
            }

            return ic;
        }


        public bool projectHasQuarterlyData(Guid projectId, Guid financialYearId, int quarter)
        {
            var dataPresent = false;
            if (quarter == 1)
            {
                int? indicatorValue =
                    db.MonthlyActuals.Where(
                        m =>
                            m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId) &&
                            (m.month == "October" || m.month == "November" || m.month == "December"))
                        .Sum(n => n.Indicatorvalue);

                if (indicatorValue > 1)
                {
                    dataPresent = true;
                }
            }
            else if (quarter == 2)
            {
                int? indicatorValue =
                    db.MonthlyActuals.Where(
                        m =>
                            m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId) &&
                            (m.month == "January" || m.month == "February" || m.month == "March"))
                        .Sum(n => n.Indicatorvalue);

                if (indicatorValue > 1)
                {
                    dataPresent = true;
                }
            }
            else if (quarter == 3)
            {
                int? indicatorValue =
                    db.MonthlyActuals.Where(
                        m =>
                            m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId) &&
                            (m.month == "April" || m.month == "May" || m.month == "June")).Sum(n => n.Indicatorvalue);

                if (indicatorValue > 1)
                {
                    dataPresent = true;
                }
            }
            else if (quarter == 4)
            {
                int? indicatorValue =
                    db.MonthlyActuals.Where(
                        m =>
                            m.projectId.Equals(projectId) && m.financialYearId.Equals(financialYearId) &&
                            (m.month == "July" || m.month == "August" || m.month == "September"))
                        .Sum(n => n.Indicatorvalue);

                if (indicatorValue > 1)
                {
                    dataPresent = true;
                }
            }


            return dataPresent;
        }
    }
}