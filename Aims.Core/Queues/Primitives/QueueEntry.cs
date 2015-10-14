
namespace Aims.Queues
{
    using System;
    using System.Threading.Tasks;

    public class QueueEntry<T> : IDisposable
        where T : class
    {
        private readonly IQueue<T> _queue;

        private bool _isCompleted;

        public QueueEntry(string id, T value, IQueue<T> queue)
        {
            this.Id = id;
            this.Value = value;
            this._queue = queue;
        }

        public string Id { get; private set; }

        public T Value { get; private set; }

        public void Complete()
        {
            if (this._isCompleted)
            {
                return;
            }

            this._isCompleted = true;
            this._queue.Complete(this.Id);
        }

        public void Abandon()
        {
            this._queue.Abandon(this.Id);
        }

        public virtual void Dispose()
        {
            if (!this._isCompleted)
            {
                this.Abandon();
            }
        }
    }

    public class QueueEntry2<T> : IDisposable
        where T : class
    {
        private readonly IQueue2<T> _queue;

        private bool _isCompleted;

        public QueueEntry2(string id, T value, IQueue2<T> queue)
        {
            this.Id = id;
            this.Value = value;
            this._queue = queue;
        }

        public string Id { get; private set; }

        public T Value { get; private set; }

        public async Task CompleteAsync()
        {
            if (this._isCompleted)
            {
                return;
            }

            this._isCompleted = true;
            await this._queue.CompleteAsync(this.Id);
        }

        public async Task AbandonAsync()
        {
            await this._queue.AbandonAsync(this.Id);
        }

        public virtual void Dispose()
        {
            if (!this._isCompleted)
            {
                this.AbandonAsync().Wait();
            }
        }
    }
}