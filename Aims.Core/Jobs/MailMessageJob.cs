namespace Aims.Core.Jobs
{
    #region References

    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using Aims.Jobs;
    using Aims.Queues;
    using Mail;
    using NLog.Fluent;
    using Queues.Models;

    #endregion

    public class MailMessageJob : JobBase
    {
        private readonly IQueue<MailMessage> _queue;

        private readonly IMailSender _mailSender;

        public MailMessageJob(IQueue<MailMessage> queue, IMailSender mailSender)
        {
            _queue = queue;
            _mailSender = mailSender;
        }

        protected override async Task<JobResult> RunInternalAsync(CancellationToken token)
        {
            Log.Info().Message("Job:Mail sender started.").Write();
            QueueEntry<MailMessage> queueEntry = null;
            try
            {
                queueEntry = _queue.Dequeue();
            }
            catch (Exception ex)
            {
                if (!(ex is TimeoutException))
                {
                    Log.Error().Message("Error trying to dequeue message: {0}", ex.Message).Write();
                    return JobResult.FromException(ex);
                }
            }

            if (queueEntry == null)
            {
                return JobResult.Success;
            }

            Log.Info().Message("Processing message '{0}'.", queueEntry.Id).Write();
            try
            {
                await _mailSender.SendAsync(queueEntry.Value);
                Log.Info()
                    .Message("Sent message: to={0} subject=\"{1}\"", queueEntry.Value.To, queueEntry.Value.Subject)
                    .Write();
            }
            catch (Exception ex)
            {
                // TODO: Change to async once vnext is released.
                Log.Fatal()
                    .Exception(ex)
                    .Message("Error sending message: id={0} error={1}", queueEntry.Id, ex.Message)
                    .Write();
                queueEntry.Abandon();
            }

            queueEntry.Complete();

            return JobResult.Success;
        }
    }
}