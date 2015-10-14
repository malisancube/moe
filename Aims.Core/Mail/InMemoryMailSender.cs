
namespace Aims.Core.Mail
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using Aims.Core.Queues.Models;

    public class InMemoryMailSender : IMailSender, IDisposable
    {
        private readonly Queue<MailMessage> _recentMessages = new Queue<MailMessage>();

        private readonly int _messagesToStore;

        private long _totalSent = 0;

        private readonly EventWaitHandle _waitHandle = new AutoResetEvent(false);

        public InMemoryMailSender(int messagesToStore = 25)
        {
            this._messagesToStore = messagesToStore;
        }

        public void WaitForSend(long count = 1, double timeoutInSeconds = 10, Action work = null)
        {
            if (count == 0)
            {
                return;
            }

            long currentCount = this._totalSent;
            if (work != null)
            {
                work();
            }

            count = count - (this._totalSent - currentCount);

            do
            {
                if (!this._waitHandle.WaitOne(TimeSpan.FromSeconds(timeoutInSeconds)))
                {
                    throw new TimeoutException();
                }

                count--;
            }
            while (count > 0);
        }

        public long TotalSent
        {
            get
            {
                return this._totalSent;
            }
        }

        public List<MailMessage> SentMessages
        {
            get
            {
                return this._recentMessages.ToList();
            }
        }

        public MailMessage LastMessage
        {
            get
            {
                return this.SentMessages.Last();
            }
        }

        public Task SendAsync(MailMessage model)
        {
            this._recentMessages.Enqueue(model);
            Interlocked.Increment(ref this._totalSent);
            this._waitHandle.Set();

            while (this._recentMessages.Count > this._messagesToStore)
            {
                this._recentMessages.Dequeue();
            }

            return Task.FromResult(0);
        }

        public void Dispose()
        {
            if (this._waitHandle != null)
            {
                this._waitHandle.Dispose();
            }
        }
    }
}