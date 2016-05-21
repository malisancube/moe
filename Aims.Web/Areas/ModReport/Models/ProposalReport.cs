using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModProposal.Models;
using Aims.Models;
using Aims.Areas.ModBusinessPlan.Models;
using System.Data.Entity.SqlServer;

namespace Aims.Areas.ModReport.Models
{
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

        private AimsDataContext db = new AimsDataContext();


        public List<Proposal> getProposalsByFinancialYear(Guid financialYearId)
        {
            proposalsByFinancialYearId = new List<Proposal>();
            ActivityLog al = new ActivityLog();
            List<ActivityLog> alog = new List<ActivityLog>();
            FinancialYear fy = db.FinancialYears.Find(financialYearId);

            //alog =(from logs in db.ActivityLogs where (logs.activityTime-fy.startDate).Days>=0 && (fy.endDate-logs.activityTime).Days>=0 && logs.activity.Equals("Create") select logs).ToList();
            alog = (from logs in db.ActivityLogs where SqlFunctions.DateDiff("day", logs.activityTime, fy.startDate) >= 0 && SqlFunctions.DateDiff("day", fy.endDate, logs.activityTime) >= 0 && logs.activity.Equals("Create") select logs).ToList();

            foreach (var item in alog)
            {
                Proposal p = new Proposal();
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
            List<Proposal> proposalFinancialYear = new List<Proposal>();
            proposalFinancialYear = getProposalsByFinancialYear(financialYearId);
            proposalFinancialYearByStatus = db.Proposals.Where(p => p.proposalStatusId.Equals(proposalStatusId)).ToList();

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
            List<Proposal> proposalByImplementingOffice = new List<Proposal>();
            proposalByImplementingOffice = (from pio in db.ProposalImplementingOffices where pio.amrefOfficeId.Equals(amrefOfficeId) select pio.Proposal).ToList();

            return proposalByImplementingOffice;
        }
        public List<Proposal> getProposalsBySupportingOffice(Guid amrefOfficeId)
        {
            List<Proposal> proposalBySupportingOffice = new List<Proposal>();
            proposalBySupportingOffice = (from pio in db.ProposalSupportOffices where pio.amrefOfficeId.Equals(amrefOfficeId) select pio.Proposals).ToList();

            return proposalBySupportingOffice;
        }
        public List<Proposal> getProposalsBySubmittingOffice(Guid amrefOfficeId)
        {
            List<Proposal> ProposalsBySubmittingOffice = new List<Proposal>();
            ProposalsBySubmittingOffice = (from pio in db.ProposalSubmittingOffices where pio.amrefOfficeId.Equals(amrefOfficeId) select pio.Proposals).ToList();

            return ProposalsBySubmittingOffice;
        }
        public List<Proposal> getProposalsByStatus(Guid statusId)
        {
            List<Proposal> proposalsByStatus = new List<Proposal>();

            proposalsByStatus = db.Proposals.Where(p => p.proposalStatusId.Equals(statusId)).ToList();

            return proposalsByStatus;

        }
        public List<Proposal> getProposalsByDonorId(Guid donorId)
        {
            List<Proposal> proposalsByDonorId = new List<Proposal>();

            proposalsByDonorId = (from pd in db.ProposalDonors where pd.donorId.Equals(donorId) select pd.Proposals).ToList();

            return proposalsByDonorId;
        }

        public List<Proposal> getProposalsByStrategicDirection(Guid strategicDirectionId)
        {
            List<Proposal> proposalByStrategicDirection = new List<Proposal>();

            proposalByStrategicDirection = (from psd in db.ProposalStrategicDirections where psd.strategicDirectionId.Equals(strategicDirectionId) select psd.Proposals).ToList();

            return proposalByStrategicDirection;
        }
        public List<Proposal> getproposalBySubmittingOfficesByStatus(Guid amrefOfficeId, Guid statusId)
        {
            List<Proposal> proposalBySubmittingOffice = getProposalsBySubmittingOffice(amrefOfficeId);
            List<Proposal> proposalByStatus = getProposalsByStatus(statusId);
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
            List<Proposal> proposalByImplementingOffice = getProposalsByImplementingOffice(amrefOfficeId);
            List<Proposal> proposalByStatus = getProposalsByStatus(statusId);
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
            List<Proposal> proposalBySupportingOffice = getProposalsBySupportingOffice(amrefOfficeId);
            List<Proposal> proposalByStatus = getProposalsByStatus(statusId);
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
            List<Proposal> proposalByDonor = getProposalsByDonorId(donorId);
            List<Proposal> proposalByStatus = getProposalsByStatus(statusId);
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