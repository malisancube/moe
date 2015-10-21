namespace Aims.Core.Mail
{
    #region References

    using Models;

    #endregion

    public interface IMailer
    {
        void SendPasswordReset(UserModel user);

        void SendVerifyEmail(UserModel user);
    }
}