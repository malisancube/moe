namespace Aims.Core.Mail
{
    #region References

    using Models;

    #endregion

    public interface IMailer
    {
        void SendPasswordReset(UserModel user);

        void SendVerifyEmail(UserModel user);

        void SendNotificationEmail(UserModel user);

        void SendProjectApprovalRequest(ProjectEmailModel projectEmail);

        void SendProjectApprovalResponse(ProjectEmailModel projectEmail);
    }
}