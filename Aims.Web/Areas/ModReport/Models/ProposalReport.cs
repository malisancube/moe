namespace Aims.Areas.ModReport.Models
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.SqlServer;
    using System.Linq;
    using Aims.Models;
    using ModProposal.Models;

    public class ProposalReport
    {
        public List<Proposal> proposalBudgetByStatusByfinancialYearId;
        //Duration
        public List<Proposal> proposalsPermanager { get; set; }
        public List<Proposal> proposalsByFinancialYearId { get; set; }
        public List<Proposal> proposalSubmittingOfficesBystatus { get; set; }
        public List<Proposal> proposalImplementingOfficesBystatus { get; set; }
        public List<Proposal> proposalsPerDonorByStatus { get; set; }
        public List<Proposal> proposalFinancialYearByStatus { get; set; }
        public List<ProposalObjective> proposalObjectivesPerDonorByStatus { get; set; }
        public List<Proposal> proposalsPerStrategicDirection { get; set; }
        public List<Proposal> proposalSupportingOfficesBystatus { get; set; }

        private readonly AimsDataContext db = new AimsDataContext();


        public List<Proposal> getProposalsByFinancialYear(Guid financialYearId)
        {
            proposalsByFinancialYearId = new List<Proposal>();
            var al = new ActivityLog();
            var alog = new List<ActivityLog>();
            var fy = db.FinancialYears.Find(financialYearId);

            //alog =(from logs in db.ActivityLogs where (logs.activityTime-fy.startDate).Days>=0 && (fy.endDate-logs.activityTime).Days>=0 && logs.activity.Equals("Create") select logs).ToList();
            alog = (from logs in db.ActivityLogs
                where
                    SqlFunctions.DateDiff("day", logs.activityTime, fy.startDate) >= 0 &&
                    SqlFunctions.DateDiff("day", fy.endDate, logs.activityTime) >= 0 && logs.activity.Equals("Create")
                select logs).ToList();

            foreach (var item in alog)
            {
                var p = new Proposal();
                p = db.Proposals.Find(item.recordId);
                if (p != null)
                {
                    proposalsByFinancialYearId.Add(p);
                }
            }
            return proposalsByFinancialYearId;
        }

        public List<Proposal> getProposalFinancialYearByStatus(Guid financialYearId, Guid proposalStatusId)
        {
            proposalFinancialYearByStatus = new List<Proposal>();
            var proposalFinancialYear = new List<Proposal>();
            proposalFinancialYear = getProposalsByFinancialYear(financialYearId);
            proposalFinancialYearByStatus =
                db.Proposals.Where(p => p.proposalStatusId.Equals(proposalStatusId)).ToList();

            proposalFinancialYearByStatus.AddRange(proposalFinancialYear);

            proposalFinancialYearByStatus.Distinct();

            return proposalFinancialYearByStatus;
        }

        public List<Proposal> getProposalsByManagerId(Guid personId)
        {
            proposalsPermanager = new List<Proposal>();

            proposalsPermanager = db.Proposals.Where(p => p.personId.Equals(personId)).ToList();

            return proposalsPermanager;
        }

        public List<Proposal> getProposalsByImplementingOffice(Guid amrefOfficeId)
        {
            var proposalByImplementingOffice = new List<Proposal>();
            proposalByImplementingOffice =
                (from pio in db.ProposalImplementingOffices
                    where pio.amrefOfficeId.Equals(amrefOfficeId)
                    select pio.Proposal).ToList();

            return proposalByImplementingOffice;
        }

        public List<Proposal> getProposalsBySupportingOffice(Guid amrefOfficeId)
        {
            var proposalBySupportingOffice = new List<Proposal>();
            proposalBySupportingOffice =
                (from pio in db.ProposalSupportOffices
                    where pio.amrefOfficeId.Equals(amrefOfficeId)
                    select pio.Proposals).ToList();

            return proposalBySupportingOffice;
        }

        public List<Proposal> getProposalsBySubmittingOffice(Guid amrefOfficeId)
        {
            var ProposalsBySubmittingOffice = new List<Proposal>();
            ProposalsBySubmittingOffice =
                (from pio in db.ProposalSubmittingOffices
                    where pio.amrefOfficeId.Equals(amrefOfficeId)
                    select pio.Proposals).ToList();

            return ProposalsBySubmittingOffice;
        }

        public List<Proposal> getProposalsByStatus(Guid statusId)
        {
            var proposalsByStatus = new List<Proposal>();

            proposalsByStatus = db.Proposals.Where(p => p.proposalStatusId.Equals(statusId)).ToList();

            return proposalsByStatus;
        }

        public List<Proposal> getProposalsByDonorId(Guid donorId)
        {
            var proposalsByDonorId = new List<Proposal>();

            proposalsByDonorId =
                (from pd in db.ProposalDonors where pd.donorId.Equals(donorId) select pd.Proposals).ToList();

            return proposalsByDonorId;
        }

        public List<Proposal> getProposalsByStrategicDirection(Guid strategicDirectionId)
        {
            var proposalByStrategicDirection = new List<Proposal>();

            proposalByStrategicDirection = (from psd in db.ProposalStrategicDirections
                where psd.strategicDirectionId.Equals(strategicDirectionId)
                select psd.Proposals).ToList();

            return proposalByStrategicDirection;
        }

        public List<Proposal> getproposalBySubmittingOfficesByStatus(Guid amrefOfficeId, Guid statusId)
        {
            var proposalBySubmittingOffice = getProposalsBySubmittingOffice(amrefOfficeId);
            var proposalByStatus = getProposalsByStatus(statusId);
            proposalSubmittingOfficesBystatus = new List<Proposal>();

            foreach (var item in proposalBySubmittingOffice)
            {
                if (proposalByStatus.Contains(item))
                {
                    proposalSubmittingOfficesBystatus.Add(item);
                }
            }

            proposalSubmittingOfficesBystatus.Distinct();

            return proposalSubmittingOfficesBystatus;
        }

        public List<Proposal> getproposalByImplementingOfficesByStatus(Guid amrefOfficeId, Guid statusId)
        {
            var proposalByImplementingOffice = getProposalsByImplementingOffice(amrefOfficeId);
            var proposalByStatus = getProposalsByStatus(statusId);
            proposalImplementingOfficesBystatus = new List<Proposal>();

            foreach (var item in proposalByImplementingOffice)
            {
                if (proposalByStatus.Contains(item))
                {
                    proposalImplementingOfficesBystatus.Add(item);
                }
            }

            proposalImplementingOfficesBystatus.Distinct();

            return proposalImplementingOfficesBystatus;
        }

        public List<Proposal> getproposalBySupportingOfficesByStatus(Guid amrefOfficeId, Guid statusId)
        {
            var proposalBySupportingOffice = getProposalsBySupportingOffice(amrefOfficeId);
            var proposalByStatus = getProposalsByStatus(statusId);
            proposalSupportingOfficesBystatus = new List<Proposal>();

            foreach (var item in proposalSupportingOfficesBystatus)
            {
                if (proposalByStatus.Contains(item))
                {
                    proposalSupportingOfficesBystatus.Add(item);
                }
            }

            proposalSupportingOfficesBystatus.Distinct();

            return proposalSupportingOfficesBystatus;
        }

        public List<Proposal> getproposalsPerDonorByStatus(Guid donorId, Guid statusId)
        {
            var proposalByDonor = getProposalsByDonorId(donorId);
            var proposalByStatus = getProposalsByStatus(statusId);
            proposalsPerDonorByStatus = new List<Proposal>();

            foreach (var item in proposalByDonor)
            {
                if (proposalByStatus.Contains(item))
                {
                    proposalsPerDonorByStatus.Add(item);
                }
            }

            proposalsPerDonorByStatus.Distinct();

            return proposalsPerDonorByStatus;
        }
    }
}