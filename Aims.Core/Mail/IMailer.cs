namespace Aims.Core.Mail
{
    #region References

    using Models;

    #endregion

    public interface IMailer
    {
        #region NOT Currently Used
        void SendPasswordReset(UserModel user);

        void SendVerifyEmail(UserModel user);

        void SendNotificationEmail(UserModel user); 
        #endregion

        void SendProjectApprovalRequest(ProjectEmailModel projectEmail);

        void SendProjectApprovalResponse(ProjectEmailModel projectEmail);

        void SendProjectCreateTarget(ProjectEmailModel projectEmail);

        void SendProjectEditTarget(ProjectEmailModel projectEmail);

        void SendProjectIndicatorValueCreate(ProjectEmailModel projectEmail);

        void SendProjectIndicatorValueEdit(ProjectEmailModel projectEmail);

        void SendProposalAddReviewerComment(ProposalEmailModel proposalEmail);

        void SendProposalCreate(ProposalEmailModel proposalEmail);

        void SendProposalSignOff(ProposalEmailModel proposalEmail);

        void SendProposalSubmit(ProposalEmailModel proposalEmail);

    }
}