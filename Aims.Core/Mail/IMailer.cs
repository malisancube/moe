
using Aims.Core.Mail.Models;

namespace Aims.Core.Mail
{

    public interface IMailer
    {
        void SendPasswordReset(UserModel user);

        void SendVerifyEmail(UserModel user);
    }
}