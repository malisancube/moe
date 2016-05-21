using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModProposal.Models;
using Aims.Models;
using Aims.Areas.ModDonor.Models;
using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModLocation.Models;
using Aims.Areas.ModBusinessPlan.Models;
using Aims.Web.Areas.ModProposal.Models;

namespace Aims.Areas.ModProposal.ViewModel
{
    public class ProposalDetail
    {
        private AimsDataContext db = new AimsDataContext();

        public Proposal proposal;
        public IEnumerable<ProposalDonor> donorList { get; set; }
        public IEnumerable<ProposalImplementingOffice> implementingOfficeList { get; set; }
        public IEnumerable<ProposalLocation> locationList { get; set; }
        public IEnumerable<ProposalObjective> objectiveList { get; set; }
        public IEnumerable<ProposalStrategicDirection> strategicDirectionList { get; set; }
        public IEnumerable<ProposalSubmission> submissionList { get; set; }
        public IEnumerable<ProposalSubmittingOffice> submittingOfficeList { get; set; }
        public IEnumerable<ProposalSupportOffice> supportOfficeList { get; set; }
        public IEnumerable<ProposalFeedback> proposalFeedbacks { get; set; }

        public IEnumerable<ProposalCorecepient> proposalCorecepients { get; set; }

        public IEnumerable<ProposalReviewer> proposalReviewers { get; set; }

        public IEnumerable<ProposalAssistantReviewer> proposalAssistantReviewers { get; set; }

        public int reviewsDone { get; set; }




        public int getReviewsDone(Guid proposalId)
        {
            int reviews = db.ProposalSubmissions.Where(s => s.proposalId == proposalId && s.reviewerSubmission == true).Count();

            return reviews;

        }
        public IEnumerable<ProposalReviewer> getProposalReviewers (Guid proposalId)
        {

            IEnumerable<ProposalReviewer> proposalReviewer;

            proposalReviewer = db.ProposalReviewers.Where(p => p.proposalId == proposalId).AsEnumerable();

            return proposalReviewer;
        }

        public IEnumerable<ProposalAssistantReviewer> getProposalAssistantReviewer(Guid proposalId)
        {
            IEnumerable<ProposalAssistantReviewer> proposalAssistantReviewers;

            proposalAssistantReviewers = db.ProposalAssistantReviewers.Where(ar => ar.proposalId == proposalId).AsEnumerable();

            return proposalAssistantReviewers;
        }


        public Proposal getProposal(Guid proposalId) 
        
        {

            proposal = db.Proposals.Find(proposalId);

            return proposal;
        }
        public IEnumerable<ProposalDonor> getDonorsById(Guid proposalId)
        {
            donorList = (from pd in db.ProposalDonors where pd.proposalId.Equals(proposalId) select pd).ToList();
            return donorList;
        }

        public IEnumerable<ProposalCorecepient> getProposalCorecepients(Guid proposalId)
        {
            proposalCorecepients = db.ProposalCorecepients.Where(c => c.proposalId == proposalId).ToList().AsEnumerable();

            return proposalCorecepients;


        }
        public IEnumerable<ProposalImplementingOffice> getImplementingOfficesById(Guid proposalId)
        {
            implementingOfficeList = (from ol in db.ProposalImplementingOffices where ol.proposalId.Equals(proposalId) select ol).ToList();
            return implementingOfficeList;
        }

        public IEnumerable<ProposalLocation> getLocationsById(Guid proposalId)
        {
            locationList = (from pl in db.ProposalLocations where pl.proposalId.Equals(proposalId) select pl).ToList();
            return locationList;
        }


        public IEnumerable<ProposalObjective> getObjectivesById(Guid proposalId) 
        {
            objectiveList = (from po in db.ProposalObjectives where po.proposalId.Equals(proposalId) select po).ToList();
            return objectiveList;
        }
        public IEnumerable<ProposalStrategicDirection> getStrategicDirectionById(Guid proposalId)
        { 
            strategicDirectionList=(from psd in db.ProposalStrategicDirections where psd.proposalId.Equals(proposalId) select psd).ToList();
            return strategicDirectionList;
        }

        public IEnumerable<ProposalSubmission> getSubmissionsById(Guid proposalId)
        {
           // ProposalSubmission ps = new ProposalSubmission();

            submissionList=(from psb in db.ProposalSubmissions where psb.proposalId==proposalId select psb).ToList();
            
            return submissionList;
        }

        public IEnumerable<ProposalSubmittingOffice> getSubmittingOfficesById(Guid proposalId)
        {
            submittingOfficeList = (from sbo in db.ProposalSubmittingOffices where sbo.proposalId.Equals(proposalId) select sbo).ToList();
            return submittingOfficeList;
        }

        public IEnumerable<ProposalSupportOffice> getSupportOfficeById(Guid proposalId)
        {
            supportOfficeList = (from pso in db.ProposalSupportOffices where pso.proposalId.Equals(proposalId) select pso).ToList();
            return supportOfficeList;
        }
        public IEnumerable<ProposalFeedback> getFeedbacksById(Guid proposalId)
        {
            proposalFeedbacks = db.ProposalFeedbacks.Where(p => p.proposalId == proposalId).ToList();
            return proposalFeedbacks;
        }

    }
}