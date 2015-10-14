
namespace Aims.Core.Mail.Models
{
    public class UserModel : MailModelBase
    {
        public object User { get; set; }
        public string PasswordResetToken { get; set; }
        public string EmailAddress { get; set; }
    }
}