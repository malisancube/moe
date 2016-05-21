using Aims.Areas.ModProposal.Models;
using Aims.Models;
using Aims.Web.Areas.ModProposal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aims.Web.Areas.ModProposal.ViewModels
{
    public class ReviewerViewModel
    {
      public  Proposal proposal { get; set; }

        private AimsDataContext db = new AimsDataContext();
      public ProposalReviewer reviewers { get; set; }
        
      public List<ProposalReviewerComment> reviewerComments { get; set; }

        public ReviewerViewModel getReviewerDetail(Guid proposalId)
        {
            ReviewerViewModel rvm = new ReviewerViewModel();
            rvm.proposal = new Proposal();
            rvm.reviewers = new ProposalReviewer();
            rvm.reviewerComments = new List<ProposalReviewerComment>();
            rvm.proposal = db.Proposals.Find(proposalId);
            rvm.reviewers=db.ProposalReviewers.Where(v=>v.proposalId==proposalId).FirstOrDefault();
            rvm.reviewerComments = db.ProposalReviewerComments.Where(c => c.ProposalReviewers.proposalId == proposalId&&c.signedOff==false).ToList();
            return rvm;
        }

        public ReviewerViewModel getReviewerDetail(Guid proposalId, Guid personId)
        {
            ReviewerViewModel rvm = new ReviewerViewModel();
            rvm.proposal = new Proposal();
            rvm.reviewers = new ProposalReviewer();
            rvm.reviewerComments = new List<ProposalReviewerComment>();
            rvm.proposal = db.Proposals.Find(proposalId);
            rvm.reviewers = db.ProposalReviewers.Where(v => v.proposalId == proposalId&&v.reviewerId==personId).FirstOrDefault();
            rvm.reviewerComments = db.ProposalReviewerComments.Where(c => c.ProposalReviewers.proposalId == proposalId &&c.personId==personId && c.signedOff == false).ToList();
            return rvm;
        }
    }
}