namespace Aims.Core.Mail.Models
{
    public class UserModel : MailModelBase
    {
        public object User { get; set; }
        public string PasswordResetToken { get; set; }
        public string EmailAddress { get; set; }
    }

    public class ProjectApprovalModel : UserModel
    {
        public string ProjectName { get; set; }

        public string ProjectUrl { get; set; }

        public string FinancialYear { get; set; }

        public string Month { get; set; }

    }
}