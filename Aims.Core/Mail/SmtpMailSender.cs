
namespace Aims.Core.Mail
{
    using System;
    using System.Net.Mail;
    using System.Threading;
    using System.Threading.Tasks;
    using MailMessage = Aims.Core.Queues.Models.MailMessage;

    public class SmtpMailSender : IMailSender
    {
        private long _messagesSent = 0;

        public long SentCount
        {
            get
            {
                return this._messagesSent;
            }
        }

        public async Task SendAsync(MailMessage model)
        {
            var client = new SmtpClient();
            var message = model.ToMailMessage();
            message.Headers.Add("X-Mailer-Machine", Environment.MachineName);
            message.Headers.Add("X-Mailer-Date", DateTime.Now.ToString());

            await client.SendMailAsync(message);

            Interlocked.Increment(ref this._messagesSent);
        }
    }
}