//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using Aims.Areas.ModProposal.Models;
//using Aims.Areas.ModReport.Models;
//using System.Web.Mvc;
//using Aims.Areas.ModDonor.Models;
//using Aims.Areas.ModBusinessPlan.Models;
//using Aims.ViewModel;
//using Aims.Areas.ModAmrefOffice.Models;
//using DotNet.Highcharts;
//using DotNet.Highcharts.Options;
//using DotNet.Highcharts.Enums;
//using DotNet.Highcharts.Helpers;
//using Aims.Models;

//namespace Aims.Areas.ModReport.ViewModels
//{
//    public class ProposalReportViewModel
//    {
//        private AimsDataContext db = new AimsDataContext();

//        public List<ItemCount> proposalByDonorCategory { get; set; }

//        public List<ItemCount> proposalByImplementingOffice { get; set; }

//        public List<ItemCount> proposalBySubmittingOffice { get; set; }

//        public List<ItemCount> proposalBySupportingOffice { get; set; }

//        public List<ItemCount> proposalByStrategicDirection { get; set; }

//        public Highcharts proposalImplementingOfficesChart { get; set; }

//        public Highcharts proposalStrategicDirectionsChart { get; set; }

//        public Highcharts proposalSubmittingOfficeChart { get; set; }

//        public Highcharts proposalSupportingOfficeChart { get; set; }

//        public Highcharts proposalDonorCategoryChart { get; set; }


//        public List<ItemCount> getProposalByDonorCategory(Guid financialYearId)
//        {
//            FinancialYear fy = new FinancialYear();
//            fy = db.FinancialYears.Find(financialYearId);
//            List<ProposalDonor> proposalDonors = new List<ProposalDonor>();
//            List<DonorCategoryType> donorCategories = new List<DonorCategoryType>();
//            List<Proposal> successfulProposals = new List<Proposal>();
//            List<ActivityLog> al = new List<ActivityLog>();
//            List<ItemCount> ic = new List<ItemCount>();

//            al = (from a in db.ActivityLogs where (DateTime.Compare(fy.endDate, a.activityTime) >= 0) select a).ToList();

//            foreach (var item in al)
//            {
//                Proposal p = new Proposal();
//                p = (from pp in db.Proposals where pp.proposalId.Equals(item.recordId) && pp.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select pp).FirstOrDefault();

//                if (p != null)
//                {
//                    successfulProposals.Add(p);
//                }

//            }

//            foreach (var item in successfulProposals)
//            {
//                ProposalDonor pd = new ProposalDonor();
//                pd = db.ProposalDonors.Where(d => d.proposalId.Equals(item.proposalId)).FirstOrDefault();

//                if (pd != null && !donorCategories.Contains(pd.Donors.DonorCategoryTypes))
//                {
//                    donorCategories.Add(pd.Donors.DonorCategoryTypes);
//                }
//            }

//            foreach (var item in donorCategories)
//            {
//                ItemCount c = new ItemCount();
//                List<Proposal> allProposals = new List<Proposal>();

//                allProposals = db.Proposals.Where(p => p.financialYearId.Equals(financialYearId)).ToList();

//                c.itemName = item.categoryName;
//                c.itemNumber = (from s in db.ProposalDonors where s.Donors.donorCategoryTypeId.Equals(item.donorCategoryTypeId) select s).Count();
//                c.statusNumber = (from s in db.ProposalDonors where s.Donors.donorCategoryTypeId.Equals(item.donorCategoryTypeId) && s.Proposals.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select s.Proposals).Count();
//                ic.Add(c);
//            }
//            return ic;
//        }

//        public List<ItemCount> getProposalByImplementingOffice(Guid financialYearId)
//        {
//            FinancialYear fy = new FinancialYear();
//            fy = db.FinancialYears.Find(financialYearId);
//            List<AmrefOffice> pio = new List<AmrefOffice>();
//            List<Proposal> successfulProposals = new List<Proposal>();
//            List<ItemCount> ic = new List<ItemCount>();

//            successfulProposals = (from pp in db.Proposals where pp.financialYearId.Equals(financialYearId) && pp.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select pp).ToList();

//            foreach (var item in successfulProposals)
//            {
//                AmrefOffice ao = new AmrefOffice();
//                ao = (from i in db.ProposalImplementingOffices where i.proposalId.Equals(item.proposalId) select i.AmrefOffices).FirstOrDefault();
//                if (!pio.Contains(ao))
//                {
//                    pio.Add(ao);
//                }
//            }

//            foreach (var item in pio)
//            {
//                ItemCount c = new ItemCount();
//                List<Proposal> allProposals = new List<Proposal>();

//                allProposals = db.Proposals.Where(p => p.financialYearId.Equals(financialYearId)).ToList();

//                c.itemName = item.amrefOfficeName;
//                c.itemNumber = (from s in db.ProposalImplementingOffices where s.Id.Equals(item.Id) && s.Proposal.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select s.Proposal).Count();
//                ic.Add(c);
//            }
//            return ic;
//        }

//        public List<ItemCount> getProposalBySubmittingOffice(Guid financialYearId)
//        {
//            FinancialYear fy = new FinancialYear();
//            fy = db.FinancialYears.Find(financialYearId);
//            List<AmrefOffice> pio = new List<AmrefOffice>();
//            List<Proposal> successfulProposals = new List<Proposal>();
//            List<ItemCount> ic = new List<ItemCount>();

//            successfulProposals = (from pp in db.Proposals where pp.financialYearId.Equals(financialYearId) select pp).ToList();

//            foreach (var item in successfulProposals)
//            {
//                AmrefOffice ao = new AmrefOffice();
//                ao = (from i in db.ProposalSubmittingOffices where i.proposalId.Equals(item.proposalId) select i.AmrefOffices).FirstOrDefault();
//                if (!pio.Contains(ao))
//                {
//                    pio.Add(ao);
//                }
//            }

//            foreach (var item in pio)
//            {
//                ItemCount c = new ItemCount();
//                List<Proposal> allProposals = new List<Proposal>();

//                allProposals = db.Proposals.Where(p => p.financialYearId.Equals(financialYearId)).ToList();

//                c.itemName = item.amrefOfficeName;
//                c.itemNumber = (from n in db.ProposalSubmittingOffices where n.Id.Equals(item.Id) select n).Count();
//                c.statusNumber = (from s in db.ProposalSubmittingOffices where s.Id.Equals(item.Id) && s.Proposals.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select s.Proposals).Count();
//                ic.Add(c);
//            }
//            return ic;
//        }

//        public List<ItemCount> getProposalBySupportingOffice(Guid financialYearId)
//        {
//            FinancialYear fy = new FinancialYear();
//            fy = db.FinancialYears.Find(financialYearId);
//            List<AmrefOffice> pso = new List<AmrefOffice>();
//            List<Proposal> successfulProposals = new List<Proposal>();
//            List<ItemCount> ic = new List<ItemCount>();

//            successfulProposals = (from pp in db.Proposals where pp.financialYearId.Equals(financialYearId) && pp.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select pp).ToList();

//            foreach (var item in successfulProposals)
//            {
//                AmrefOffice ao = new AmrefOffice();
//                ao = (from i in db.ProposalSupportOffices where i.proposalId.Equals(item.proposalId) select i.AmrefOffices).FirstOrDefault();
//                if (!pso.Contains(ao))
//                {
//                    pso.Add(ao);
//                }
//            }

//            foreach (var item in pso)
//            {
//                ItemCount c = new ItemCount();
//                List<Proposal> allProposals = new List<Proposal>();

//                allProposals = db.Proposals.Where(p => p.financialYearId.Equals(financialYearId)).ToList();

//                c.itemName = item.amrefOfficeName;
//                c.itemNumber = (from s in db.ProposalSupportOffices where s.Id.Equals(item.Id) select s).Count();
//                c.statusNumber = (from s in db.ProposalSupportOffices where s.Id.Equals(item.Id) && s.Proposals.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select s.Proposals).Count();
//                ic.Add(c);
//            }
//            return ic;
//        }

//        public List<ItemCount> getProposalByStrategicDirection(Guid financialYearId)
//        {
//            FinancialYear fy = new FinancialYear();
//            fy = db.FinancialYears.Find(financialYearId);
//            List<StrategicDirection> psd = new List<StrategicDirection>();
//            List<Proposal> successfulProposals = new List<Proposal>();
//            List<ItemCount> ic = new List<ItemCount>();

//            successfulProposals = (from pp in db.Proposals where pp.financialYearId.Equals(financialYearId) && pp.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select pp).ToList();

//            foreach (var item in successfulProposals)
//            {
//                StrategicDirection sd = new StrategicDirection();
//                sd = (from i in db.ProposalStrategicDirections where i.proposalId.Equals(item.proposalId) select i.StrategicDirections).FirstOrDefault();
//                if (!psd.Contains(sd))
//                {
//                    psd.Add(sd);
//                }
//            }

//            foreach (var item in psd)
//            {
//                ItemCount c = new ItemCount();
//                List<Proposal> allProposals = new List<Proposal>();

//                allProposals = db.Proposals.Where(p => p.financialYearId.Equals(financialYearId)).ToList();

//                c.itemName = item.strategicDirectionName;
//                c.itemNumber = (from s in db.ProposalStrategicDirections where s.strategicDirectionId.Equals(item.strategicDirectionId) select s).Count();
//                c.statusNumber = (from s in db.ProposalStrategicDirections where s.strategicDirectionId.Equals(item.strategicDirectionId) && s.Proposals.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select s.Proposals).Count();
//                ic.Add(c);
//            }
//            return ic;
//        }

//        public Highcharts getProposalImplementingOfficesChart(Guid financialYearId)
//        {
//            FinancialYear fy = new FinancialYear();
//            fy = db.FinancialYears.Find(financialYearId);
//            List<AmrefOffice> pio = new List<AmrefOffice>();
//            List<Proposal> successfulProposals = new List<Proposal>();
//            List<ItemCount> ic = new List<ItemCount>();

//            successfulProposals = (from pp in db.Proposals where pp.financialYearId.Equals(financialYearId) && pp.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select pp).ToList();

//            foreach (var item in successfulProposals)
//            {
//                AmrefOffice ao = new AmrefOffice();
//                ao = (from i in db.ProposalImplementingOffices where i.proposalId.Equals(item.proposalId) select i.AmrefOffices).FirstOrDefault();
//                if (!pio.Contains(ao))
//                {
//                    pio.Add(ao);
//                }
//            }

//            foreach (var item in pio)
//            {
//                ItemCount c = new ItemCount();
//                List<Proposal> allProposals = new List<Proposal>();

//                allProposals = db.Proposals.Where(p => p.financialYearId.Equals(financialYearId)).ToList();

//                c.itemName = item.amrefOfficeName;
//                c.itemNumber = (from s in db.ProposalImplementingOffices where s.Id.Equals(item.Id) && s.Proposal.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select s.Proposal).Count();
//                ic.Add(c);
//            }
//            var xOffices = pio.Select(i => i.amrefOfficeName).ToArray();
//            var yProposals = ic.Select(i => new object[] { i.itemNumber }).ToArray();

//            var chart = new Highcharts("chart_io")
//                  .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
//                  .SetTitle(new Title { Text = "Proposals By Implementing Offices" })
//                  .SetXAxis(new XAxis { Categories = xOffices })
//                  .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Proposals" } })
//                  .SetSeries(new[]
//                    {
//                        new Series {Name = "Number", Data = new Data(yProposals)}
//                    });

//            return chart;
//        }

//        public Highcharts getProposalStrategicDirectionsChart(Guid financialYearId)
//        {
//            FinancialYear fy = new FinancialYear();
//            fy = db.FinancialYears.Find(financialYearId);
//            List<StrategicDirection> psd = new List<StrategicDirection>();
//            List<Proposal> successfulProposals = new List<Proposal>();
//            List<ItemCount> ic = new List<ItemCount>();

//            successfulProposals = (from pp in db.Proposals where pp.financialYearId.Equals(financialYearId) && pp.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select pp).ToList();

//            foreach (var item in successfulProposals)
//            {
//                StrategicDirection sd = new StrategicDirection();
//                sd = (from i in db.ProposalStrategicDirections where i.proposalId.Equals(item.proposalId) select i.StrategicDirections).FirstOrDefault();
//                if (!psd.Contains(sd))
//                {
//                    psd.Add(sd);
//                }
//            }

//            foreach (var item in psd)
//            {
//                ItemCount c = new ItemCount();
//                List<Proposal> allProposals = new List<Proposal>();

//                allProposals = db.Proposals.Where(p => p.financialYearId.Equals(financialYearId)).ToList();

//                c.itemName = item.strategicDirectionName;
//                c.itemNumber = (from s in db.ProposalStrategicDirections where s.strategicDirectionId.Equals(item.strategicDirectionId) && s.Proposals.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select s.Proposals).Count();
//                ic.Add(c);
//            }
//            var xStrategicDirections = psd.Select(i => i.strategicDirectionName).ToArray();
//            var yProposals = ic.Select(i => new object[] { i.itemNumber }).ToArray();

//            var chart = new Highcharts("chart_sd")
//                  .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
//                  .SetTitle(new Title { Text = "Proposals By Strategic Directions" })
//                  .SetXAxis(new XAxis { Categories = xStrategicDirections })
//                  .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Proposals" } })
//                  .SetSeries(new[]
//                    {
//                        new Series {Name = "Number", Data = new Data(yProposals)}
//                    });

//            return chart;
//        }

//        public Highcharts getProposalSubmittingOfficeChart(Guid financialYearId)
//        {
//            FinancialYear fy = new FinancialYear();
//            fy = db.FinancialYears.Find(financialYearId);
//            List<AmrefOffice> pio = new List<AmrefOffice>();
//            List<Proposal> successfulProposals = new List<Proposal>();
//            List<ItemCount> ic = new List<ItemCount>();

//            successfulProposals = (from pp in db.Proposals where pp.financialYearId.Equals(financialYearId) && pp.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select pp).ToList();

//            foreach (var item in successfulProposals)
//            {
//                AmrefOffice ao = new AmrefOffice();
//                ao = (from i in db.ProposalSubmittingOffices where i.proposalId.Equals(item.proposalId) select i.AmrefOffices).FirstOrDefault();
//                if (!pio.Contains(ao))
//                {
//                    pio.Add(ao);
//                }
//            }

//            foreach (var item in pio)
//            {
//                ItemCount c = new ItemCount();
//                List<Proposal> allProposals = new List<Proposal>();

//                allProposals = db.Proposals.Where(p => p.financialYearId.Equals(financialYearId)).ToList();

//                c.itemName = item.amrefOfficeName;
//                c.itemNumber = (from s in db.ProposalSubmittingOffices where s.Id.Equals(item.Id) && s.Proposals.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select s.Proposals).Count();
//                c.statusNumber = allProposals.Where(p => p.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL")).Count();
//                ic.Add(c);
//            }
//            var xOffices = pio.Select(i => i.amrefOfficeName).ToArray();
//            var yProposals = ic.Select(i => new object[] { i.itemNumber }).ToArray();

//            var chart = new Highcharts("chart_sbo")
//                  .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
//                  .SetTitle(new Title { Text = "Proposals By Submitting Offices" })
//                  .SetXAxis(new XAxis { Categories = xOffices })
//                  .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Proposals" } })
//                  .SetSeries(new[]
//                    {
//                        new Series {Name = "Number", Data = new Data(yProposals)}
//                    });

//            return chart;
//        }

//        public Highcharts getProposalSupportingOfficeChart(Guid financialYearId)
//        {
//            FinancialYear fy = new FinancialYear();
//            fy = db.FinancialYears.Find(financialYearId);
//            List<AmrefOffice> pso = new List<AmrefOffice>();
//            List<Proposal> successfulProposals = new List<Proposal>();
//            List<ItemCount> ic = new List<ItemCount>();

//            successfulProposals = (from pp in db.Proposals where pp.financialYearId.Equals(financialYearId) && pp.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select pp).ToList();

//            foreach (var item in successfulProposals)
//            {
//                AmrefOffice ao = new AmrefOffice();
//                ao = (from i in db.ProposalSupportOffices where i.proposalId.Equals(item.proposalId) select i.AmrefOffices).FirstOrDefault();
//                if (!pso.Contains(ao))
//                {
//                    pso.Add(ao);
//                }
//            }

//            foreach (var item in pso)
//            {
//                ItemCount c = new ItemCount();
//                List<Proposal> allProposals = new List<Proposal>();

//                allProposals = db.Proposals.Where(p => p.financialYearId.Equals(financialYearId)).ToList();

//                c.itemName = item.amrefOfficeName;
//                c.itemNumber = (from s in db.ProposalSupportOffices where s.Id.Equals(item.Id) && s.Proposals.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select s.Proposals).Count();
//                ic.Add(c);
//            }
//            var xOffices = pso.Select(i => i.amrefOfficeName).ToArray();
//            var yProposals = ic.Select(i => new object[] { i.itemNumber }).ToArray();

//            var chart = new Highcharts("chart_spo")
//                  .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
//                  .SetTitle(new Title { Text = "Proposals By Supporting Offices" })
//                  .SetXAxis(new XAxis { Categories = xOffices })
//                  .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Proposals" } })
//                  .SetSeries(new[]
//                    {
//                        new Series {Name = "Number", Data = new Data(yProposals)}
//                    });

//            return chart;
//        }

//        public Highcharts getProposalDonorCategoryChart(Guid financialYearId)
//        {
//            FinancialYear fy = new FinancialYear();
//            fy = db.FinancialYears.Find(financialYearId);
//            List<ProposalDonor> proposalDonors = new List<ProposalDonor>();
//            List<DonorCategoryType> donorCategories = new List<DonorCategoryType>();
//            List<Proposal> successfulProposals = new List<Proposal>();
//            List<ActivityLog> al = new List<ActivityLog>();
//            List<ItemCount> ic = new List<ItemCount>();

//            al = (from a in db.ActivityLogs where (DateTime.Compare(fy.endDate, a.activityTime) >= 0) select a).ToList();

//            foreach (var item in al)
//            {
//                Proposal p = new Proposal();
//                p = (from pp in db.Proposals where pp.proposalId.Equals(item.recordId) && pp.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select pp).FirstOrDefault();

//                if (p != null)
//                {
//                    successfulProposals.Add(p);
//                }

//            }

//            foreach (var item in successfulProposals)
//            {
//                ProposalDonor pd = new ProposalDonor();
//                pd = db.ProposalDonors.Where(d => d.proposalId.Equals(item.proposalId)).FirstOrDefault();

//                if (pd != null && !donorCategories.Contains(pd.Donors.DonorCategoryTypes))
//                {
//                    donorCategories.Add(pd.Donors.DonorCategoryTypes);
//                }
//            }

//            foreach (var item in donorCategories)
//            {
//                ItemCount c = new ItemCount();
//                List<Proposal> allProposals = new List<Proposal>();

//                allProposals = db.Proposals.Where(p => p.financialYearId.Equals(financialYearId)).ToList();

//                c.itemName = item.categoryName;
//                c.itemNumber = (from s in db.ProposalDonors where s.Donors.donorCategoryTypeId.Equals(item.donorCategoryTypeId) && s.Proposals.ProposalStatuses.proposalStatusName.Equals("SUCCESSFUL") select s.Proposals).Count();
//                ic.Add(c);
//            }
//            var xOffices = donorCategories.Select(i => i.categoryName).ToArray();
//            var yDonors = ic.Select(i => new object[] { i.itemNumber }).ToArray();

//            var chart = new Highcharts("chart_dc")
//                  .InitChart(new Chart { DefaultSeriesType = ChartTypes.Column })
//                  .SetTitle(new Title { Text = "Proposals By Donors" })
//                  .SetXAxis(new XAxis { Categories = xOffices })
//                  .SetYAxis(new YAxis { Title = new YAxisTitle { Text = "Number of Proposals" } })
//                  .SetSeries(new[]
//                    {
//                        new Series {Name = "Number", Data = new Data(yDonors)}
//                    });

//            return chart;
//        }
//    }
//}