namespace Aims.Core.Mail
{
    #region References

    using System.Collections.Generic;
    using System.Net.Mail;
    using Aims.Queues;
    using Models;
    using RazorSharpEmail;
    using MailMessage = Queues.Models.MailMessage;

    #endregion

    public class Mailer : IMailer
    {
        private readonly IEmailGenerator _emailGenerator;

        private readonly IQueue<MailMessage> _queue;

        public Mailer(IEmailGenerator emailGenerator, IQueue<MailMessage> queue)
        {
            _emailGenerator = emailGenerator;
            _queue = queue;
        }
        #region Unused For now

        public void SendPasswordReset(UserModel user)
        {
            if (user == null || string.IsNullOrEmpty(user.PasswordResetToken))
            {
                return;
            }

            var msg = _emailGenerator.GenerateMessage(
                new UserModel
                {
                    User = user,
                    BaseUrl = Settings.Current.BaseURL
                },
                "PasswordReset");
            msg.To.Add(user.EmailAddress);

            QueueMessage(msg);
        }

        public void SendVerifyEmail(UserModel user)
        {
            var msg = _emailGenerator.GenerateMessage(
                new UserModel
                {
                    User = user,
                    BaseUrl = Settings.Current.BaseURL
                },
                "VerifyEmail");
            msg.To.Add(user.EmailAddress);

            QueueMessage(msg);
        }

        public void SendNotificationEmail(UserModel user)
        {
            var msg = _emailGenerator.GenerateMessage(
                new UserModel
                {
                    User = user,
                    BaseUrl = Settings.Current.BaseURL
                },
                "NotificationEmail");
            msg.To.Add(user.EmailAddress);

            QueueMessage(msg);
        } 
        #endregion

        public void SendProjectApprovalRequest(ProjectEmailModel projectEmail)
        {
            projectEmail.BaseUrl = Settings.Current.BaseURL;
            var msg = _emailGenerator.GenerateMessage(projectEmail, "ProjectApprovalRequest");
            msg.To.Add(projectEmail.EmailAddress);
            QueueMessage(msg);
        }

        public void SendProjectApprovalResponse(ProjectEmailModel projectEmail)
        {
            projectEmail.BaseUrl = Settings.Current.BaseURL;
            var msg = _emailGenerator.GenerateMessage(projectEmail, "ProjectApprovalResponse");
            msg.To.Add(projectEmail.EmailAddress);
            QueueMessage(msg);
        }

        public void SendProjectCreateTarget(ProjectEmailModel projectEmail)
        {
            projectEmail.BaseUrl = Settings.Current.BaseURL;
            var msg = _emailGenerator.GenerateMessage(projectEmail, "ProjectCreateTarget");
            msg.To.Add(projectEmail.EmailAddress);
            QueueMessage(msg);
        }

        public void SendProjectEditTarget(ProjectEmailModel projectEmail)
        {
            projectEmail.BaseUrl = Settings.Current.BaseURL;
            var msg = _emailGenerator.GenerateMessage(projectEmail, "ProjectEditTarget");
            msg.To.Add(projectEmail.EmailAddress);
            QueueMessage(msg);
        }

        public void SendProjectIndicatorValueCreate(ProjectEmailModel projectEmail)
        {
            projectEmail.BaseUrl = Settings.Current.BaseURL;
            var msg = _emailGenerator.GenerateMessage(projectEmail, "ProjectIndicatorValueCreate");
            msg.To.Add(projectEmail.EmailAddress);
            QueueMessage(msg);
        }

        public void SendProjectIndicatorValueEdit(ProjectEmailModel projectEmail)
        {
            projectEmail.BaseUrl = Settings.Current.BaseURL;
            var msg = _emailGenerator.GenerateMessage(projectEmail, "ProjectIndicatorValueEdit");
            msg.To.Add(projectEmail.EmailAddress);
            QueueMessage(msg);
        }

        public void SendProposalAddReviewerComment(ProposalEmailModel proposalEmail)
        {
            proposalEmail.BaseUrl = Settings.Current.BaseURL;
            var msg = _emailGenerator.GenerateMessage(proposalEmail, "ProposalAddReviewerComment");
            msg.To.Add(proposalEmail.EmailAddress);
            QueueMessage(msg);
        }

        public void SendProposalCreate(ProposalEmailModel proposalEmail)
        {
            proposalEmail.BaseUrl = Settings.Current.BaseURL;
            var msg = _emailGenerator.GenerateMessage(proposalEmail, "ProposalCreate");
            msg.To.Add(proposalEmail.EmailAddress);
            QueueMessage(msg);
        }

        public void SendProposalSignOff(ProposalEmailModel proposalEmail)
        {
            proposalEmail.BaseUrl = Settings.Current.BaseURL;
            var msg = _emailGenerator.GenerateMessage(proposalEmail, "ProposalSignOff");
            msg.To.Add(proposalEmail.EmailAddress);
            QueueMessage(msg);
        }

        public void SendProposalSubmit(ProposalEmailModel proposalEmail)
        {
            proposalEmail.BaseUrl = Settings.Current.BaseURL;
            var msg = _emailGenerator.GenerateMessage(proposalEmail, "ProposalSubmit");
            msg.To.Add(proposalEmail.EmailAddress);
            QueueMessage(msg);
        }

        private void QueueMessage(System.Net.Mail.MailMessage message)
        {
            _queue.Enqueue(message.ToMailMessage());
        }

    }
}