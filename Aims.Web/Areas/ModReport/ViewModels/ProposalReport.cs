namespace Aims.Areas.ModReport.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Aims.Models;
    using DotNet.Highcharts;
    using ModAmrefOffice.Models;
    using ModBusinessPlan.Models;
    using ModDonor.Models;
    using Models;
    using ModProposal.Models;

    public class ProposalReport : ReportUtils
    {
        private readonly AimsDataContext db = new AimsDataContext();
        public List<ProposalStatus> proposalStatuses = new List<ProposalStatus>();
        public List<ItemCount> ProposalsBySDList { get; set; }
        public Highcharts ProposalsBySDListChart { get; set; }
        public List<ItemCount> ProposalsBySuccessRate { get; set; }
        public Highcharts ProposalsBySuccessRateChart { get; set; }
        public List<ItemCount> ProposalsByDonorList { get; set; }
        public Highcharts ProposalsByDonorListChart { get; set; }
        public List<ItemCount> SupportOfficeProposalCount { get; set; }
        public Highcharts SupportOfficeProposalCountChart { get; set; }
        public List<ItemCount> countryOfficesProposalCount { get; set; }
        public Highcharts countryOfficesProposalCountChart { get; set; }

        public List<ProposalStatus> getAllProposalStatuses()
        {
            return db.ProposalStatus.ToList();
        }

        public int getProposalSDStatusCountByStatusName(Guid strategicDirectionId, string proposalStatusName,
            Guid financialYearId)
        {
            int proposalStatus = (from p in db.ProposalStrategicDirections
                where
                    p.Proposals.ProposalStatuses.proposalStatusName.Equals(proposalStatusName) &&
                    p.Proposals.fincancialYearId.Equals(financialYearId)
                select p.Proposals).Count();

            return proposalStatus;
        }


        public List<AmrefOffice> getAllSubmittingOffices()
        {
            return db.ProposalSubmittingOffices.Select(so => so.AmrefOffices).Distinct().ToList();
        }

        public List<AmrefOffice> getAllImplementingOffices()
        {
            return db.ProposalImplementingOffices.Select(io => io.AmrefOffices).Distinct().ToList();
        }

        public List<AmrefOffice> getAllSupportOffices()
        {
            return db.ProposalSupportOffices.Select(so => so.AmrefOffices).Distinct().ToList();
        }

        public List<Donor> getAllDonors(Guid fincancialYearId)
        {
            return
                db.ProposalDonors.Where(d => d.Proposals.FinancialYears.fincancialYearId.Equals(fincancialYearId))
                    .Select(d => d.Donors)
                    .Distinct()
                    .ToList();
        }

        public List<DonorCategoryType> getAllDonorCategoryTypes()
        {
            return db.DonorCategoryTypes.Distinct().ToList();
        }

        public ItemCount CountProposalsBySD(Guid fincancialYearId, Guid proposalStatusId, Guid strategicDirectionId)
        {
            var ic = new ItemCount();
            ic.itemName = db.StrategicDirections.Find(strategicDirectionId).strategicDirectionName;
            ic.itemNumber =
                db.ProposalStrategicDirections.Where(
                    psd =>
                        psd.strategicDirectionId.Equals(strategicDirectionId) &&
                        psd.Proposals.proposalStatusId.Equals(proposalStatusId) &&
                        psd.Proposals.FinancialYears.fincancialYearId.Equals(fincancialYearId))
                    .Select(p => p.Proposals)
                    .Distinct()
                    .ToList()
                    .Count();
            return ic;
        }

        public List<Proposal> getAllProposalsInCurrentFinancialYear()
        {
            var proposals = new List<Proposal>();
            Guid fy = getCurrentFinancialYear().fincancialYearId;
            try
            {
                proposals = (from p in db.Proposals where (p.fincancialYearId == fy) select p).ToList();
            }
            catch
            {
                proposals = new List<Proposal>();

                return proposals;
            }
            return proposals;
        }


        public List<ItemCount> getProposalsBySDList()
        {
            ProposalsBySDList = new List<ItemCount>();
            var sd = new List<StrategicDirection>();
            sd = db.StrategicDirections.ToList();
            foreach (var item in sd)
            {
                var c = new ItemCount();
                c.itemName = item.strategicDirectionName;
                c.itemNumber =
                    db.ProposalStrategicDirections.Where(p => p.strategicDirectionId.Equals(item.strategicDirectionId))
                        .Count();
                ProposalsBySDList.Add(c);
            }


            return ProposalsBySDList;
        }


        public List<ItemCount> getProposalsSuccessRate()
        {
            ProposalsBySuccessRate = new List<ItemCount>();
            var proposals = new List<Proposal>();
            var ps = new List<ProposalStatus>();
            Guid fy = getCurrentFinancialYear().fincancialYearId;
            ps = db.ProposalStatus.ToList();
            proposals = getAllProposalsInCurrentFinancialYear();
            foreach (var item in ps)
            {
                var c = new ItemCount();
                c.itemName = item.proposalStatusName;
                c.itemNumber = proposals.Where(p => p.proposalStatusId.Equals(item.proposalStatusId)).Count();
                ProposalsBySuccessRate.Add(c);
            }


            return ProposalsBySuccessRate;
        }

        public List<ItemCount> getProposalsByDonorList()
        {
            var proposalDonors = new List<ProposalDonor>();
            var donorCount = new List<ItemCount>();
            Guid fy = getCurrentFinancialYear().fincancialYearId;
            var donors = new List<Donor>();
            proposalDonors = (from p in db.ProposalDonors where p.Proposals.fincancialYearId == (fy) select p).ToList();
            donors = (from pd in proposalDonors select pd.Donors).Distinct().ToList();

            foreach (var item in donors)
            {
                var ic = new ItemCount();
                ic.itemName = item.donorName;
                ic.itemNumber = proposalDonors.Where(d => d.donorId.Equals(item.donorId)).Count();
                donorCount.Add(ic);
            }

            return donorCount;
        }

        public List<ItemCount> getSupportOfficeProposalCount()
        {
            var supportOffices = new List<AmrefOffice>();
            var proposals = new List<Proposal>();
            var proposalSupportOffice = new List<ProposalSupportOffice>();
            supportOffices = (from c in db.ProposalSupportOffices select c.AmrefOffices).Distinct().ToList();
            SupportOfficeProposalCount = new List<ItemCount>();
            proposals = getAllProposalsInCurrentFinancialYear();

            foreach (var item in proposals)
            {
                var pio = new List<ProposalSupportOffice>();
                pio = db.ProposalSupportOffices.Where(p => p.proposalId.Equals(item.proposalId)).Distinct().ToList();
                proposalSupportOffice.AddRange(pio);
            }

            foreach (var item in supportOffices)
            {
                var ic = new ItemCount();

                ic.itemName = item.amrefOfficeName;
                ic.itemNumber = proposalSupportOffice.Where(i => i.amrefOfficeId.Equals(item.amrefOfficeId)).Count();

                SupportOfficeProposalCount.Add(ic);
            }

            return SupportOfficeProposalCount;
        }

        public List<ItemCount> getProposalByImplementingOffice()
        {
            var implementingOffices = new List<AmrefOffice>();
            var proposals = new List<Proposal>();
            var proposalImplementingOffice = new List<ProposalImplementingOffice>();
            implementingOffices = (from c in db.ProposalImplementingOffices select c.AmrefOffices).Distinct().ToList();
            implementingOffices.Distinct();
            countryOfficesProposalCount = new List<ItemCount>();
            proposals = getAllProposalsInCurrentFinancialYear();


            foreach (var item in proposals)
            {
                var pio = new List<ProposalImplementingOffice>();
                pio =
                    (from p in db.ProposalImplementingOffices where p.proposalId.Equals(item.proposalId) select p)
                        .ToList();
                foreach (var p in pio)
                {
                    if (!proposalImplementingOffice.Contains(p))
                    {
                        proposalImplementingOffice.Add(p);
                    }
                }
            }

            foreach (var item in implementingOffices)
            {
                var ic = new ItemCount();

                ic.itemName = item.amrefOfficeName;
                ic.itemNumber =
                    proposalImplementingOffice.Where(i => i.amrefOfficeId.Equals(item.amrefOfficeId)).Count();

                countryOfficesProposalCount.Add(ic);
            }

            return countryOfficesProposalCount;
        }

        public ItemCount CountProposalsByImplementingOffices(Guid fincancialYearId, Guid proposalStatusId,
            Guid amrefOfficeId)
        {
            var ic = new ItemCount();
            ic.itemName = db.AmrefOffices.Find(amrefOfficeId).amrefOfficeName;
            ic.itemNumber =
                db.ProposalImplementingOffices.Where(
                    i =>
                        i.Proposal.FinancialYears.fincancialYearId.Equals(fincancialYearId) &&
                        i.Proposal.proposalStatusId.Equals(proposalStatusId) && i.amrefOfficeId.Equals(amrefOfficeId))
                    .Select(i => i.Proposal)
                    .Distinct()
                    .ToList()
                    .Count();
            return ic;
        }

        public ItemCount CountProposalsBySubmittingOffices(Guid fincancialYearId, Guid proposalStatusId,
            Guid amrefOfficeId)
        {
            var ic = new ItemCount();
            ic.itemName = db.AmrefOffices.Find(amrefOfficeId).amrefOfficeName;
            ic.itemNumber =
                db.ProposalSubmittingOffices.Where(
                    i =>
                        i.Proposals.FinancialYears.fincancialYearId.Equals(fincancialYearId) &&
                        i.Proposals.proposalStatusId.Equals(proposalStatusId) && i.amrefOfficeId.Equals(amrefOfficeId))
                    .Select(i => i.Proposals)
                    .Distinct()
                    .ToList()
                    .Count();
            return ic;
        }

        public ItemCount CountProposalsBySupportingOffices(Guid fincancialYearId, Guid proposalStatusId,
            Guid amrefOfficeId)
        {
            var ic = new ItemCount();
            ic.itemName = db.AmrefOffices.Find(amrefOfficeId).amrefOfficeName;
            ic.itemNumber =
                db.ProposalSupportOffices.Where(
                    i =>
                        i.Proposals.FinancialYears.fincancialYearId.Equals(fincancialYearId) &&
                        i.Proposals.proposalStatusId.Equals(proposalStatusId) && i.amrefOfficeId.Equals(amrefOfficeId))
                    .Select(i => i.Proposals)
                    .Distinct()
                    .ToList()
                    .Count();
            return ic;
        }

        public ItemCount CountProposalsByDonors(Guid fincancialYearId, Guid proposalStatusId, Guid donorId)
        {
            var ic = new ItemCount();
            ic.itemName = db.Donors.Find(donorId).donorName;
            ic.itemNumber =
                db.ProposalDonors.Where(
                    i =>
                        i.Proposals.FinancialYears.fincancialYearId.Equals(fincancialYearId) &&
                        i.Proposals.proposalStatusId.Equals(proposalStatusId) && i.donorId.Equals(donorId))
                    .Select(i => i.Proposals)
                    .Distinct()
                    .ToList()
                    .Count();
            return ic;
        }

        public ItemCount CountProposalsByDonorCategory(Guid fincancialYearId, Guid proposalStatusId,
            Guid donorCategoryTypeId)
        {
            var ic = new ItemCount();
            ic.itemName = db.DonorCategoryTypes.Find(donorCategoryTypeId).categoryName;
            ic.itemNumber =
                db.ProposalDonors.Where(
                    i =>
                        i.Proposals.FinancialYears.fincancialYearId.Equals(fincancialYearId) &&
                        i.Proposals.proposalStatusId.Equals(proposalStatusId) &&
                        i.Donors.donorCategoryTypeId.Equals(donorCategoryTypeId))
                    .Select(i => i.Proposals)
                    .Distinct()
                    .ToList()
                    .Count();
            return ic;
        }
    }
}