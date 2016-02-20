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
                    User = user

                    // BaseUrl = Settings.Current.BaseURL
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
                    User = user

                    // BaseUrl = Settings.Current.BaseURL
                },
                "NotificationEmail");
            msg.To.Add(user.EmailAddress);

            QueueMessage(msg);
        }

        public void SendProjectApprovalRequest(ProjectEmailModel projectEmail)
        {
            var msg = _emailGenerator.GenerateMessage(projectEmail, "ProjectApprovalRequest");
            msg.To.Add(projectEmail.EmailAddress);
            QueueMessage(msg);
        }

        public void SendProjectApprovalResponse(ProjectEmailModel projectEmail)
        {
            var msg = _emailGenerator.GenerateMessage(projectEmail, "ProjectApprovalResponse");
            msg.To.Add(projectEmail.EmailAddress);
            QueueMessage(msg);
        }

        public void SendProjectCreateTarget(ProjectEmailModel projectEmail)
        {
            throw new System.NotImplementedException();
        }

        public void SendProjectEditTarget(ProjectEmailModel projectEmail)
        {
            throw new System.NotImplementedException();
        }

        public void SendProjectIndicatorValueCreate(ProjectEmailModel projectEmail)
        {
            throw new System.NotImplementedException();
        }

        public void SendProjectIndicatorValueEdit(ProjectEmailModel projectEmail)
        {
            throw new System.NotImplementedException();
        }

        public void SendProposalAddReviewerComment(ProposalEmailModel proposalEmail)
        {
            throw new System.NotImplementedException();
        }

        public void SendProposalCreate(ProposalEmailModel proposalEmail)
        {
            throw new System.NotImplementedException();
        }

        public void SendProposalSignOff(ProposalEmailModel proposalEmail)
        {
            throw new System.NotImplementedException();
        }

        public void SendProposalSubmit(ProposalEmailModel proposalEmail)
        {
            throw new System.NotImplementedException();
        }

        private void QueueMessage(System.Net.Mail.MailMessage message)
        {
            CleanAddresses(message);
            _queue.Enqueue(message.ToMailMessage());
        }

        private static void CleanAddresses(System.Net.Mail.MailMessage msg)
        {
            // Todo: Fix this
            //if (Settings.Current.WebsiteMode == WebsiteMode.Production)
            //{
            //    return;
            //}

            var invalid = new List<string>();
            invalid.AddRange(CleanAddresses(msg.To));
            invalid.AddRange(CleanAddresses(msg.CC));
            invalid.AddRange(CleanAddresses(msg.Bcc));

            if (invalid.Count == 0)
            {
                return;
            }

            if (invalid.Count <= 3)
            {
                // Todo: Uncomment next line
                // msg.Subject = string.Concat("[", invalid.ToDelimitedString(), "] ", msg.Subject).StripInvisible();
            }

            msg.To.Add(@"Settings.Current.TestEmailAddress");
        }

        private static IEnumerable<string> CleanAddresses(MailAddressCollection mac)
        {
            var invalid = new List<string>();
            for (var i = 0; i < mac.Count; i++)
            {
                // if (!Settings.Current.AllowedOutboundAddresses.Contains(v => mac[i].Address.ToLowerInvariant().Contains(v))) {
                // invalid.Add(mac[i].Address);
                // mac.RemoveAt(i);
                // i--;
                // }
            }

            return invalid;
        }
    }
}