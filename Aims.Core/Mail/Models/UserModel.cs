namespace Aims.Core.Mail.Models
{
    public class UserModel : MailModelBase
    {
        public object User { get; set; }
        public string PasswordResetToken { get; set; }
        public string EmailAddress { get; set; }
    }

    public class ProjectEmailModel : UserModel
    {
        public string ProjectName { get; set; }

        public string ProjectUrl { get; set; }

        public string FinancialYear { get; set; }

        public string Month { get; set; }

        public string Status { get; set; }
    }

    public class ProposalEmailModel : UserModel
    {
        public string ProposalTitle { get; set; }

        public string ReviewerName { get; set; }

        public string LeadReader { get; set; }

        public string ProposalUrl { get; set; }

        public string FinancialYear { get; set; }

        public string Comments { get; set; }

        public string Month { get; set; }
    }
}