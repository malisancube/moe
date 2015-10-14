
using Aims.Core;
using Aims.Core.Extensions;

namespace Aims.Queues
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using Aims.Serializer;
    using Aims.Utility;

    using NLog.Fluent;

    public class InMemoryQueue<T> : IQueue<T>
        where T : class
    {
        private readonly ConcurrentQueue<QueueInfo<T>> _queue = new ConcurrentQueue<QueueInfo<T>>();

        private readonly ConcurrentDictionary<string, QueueInfo<T>> _dequeued = new ConcurrentDictionary<string, QueueInfo<T>>();

        private readonly ConcurrentQueue<QueueInfo<T>> _deadletterQueue = new ConcurrentQueue<QueueInfo<T>>();

        private readonly AutoResetEvent _autoEvent = new AutoResetEvent(false);

        private Action<QueueEntry<T>> _workerAction;

        private bool _workerAutoComplete;

        private readonly TimeSpan _workItemTimeout = TimeSpan.FromMinutes(10);

        private readonly TimeSpan _retryDelay = TimeSpan.FromMinutes(1);

        private readonly int[] _retryMultipliers = { 1, 3, 5, 10 };

        private readonly int _retries = 2;

        private int _enqueuedCount;

        private int _dequeuedCount;

        private int _completedCount;

        private int _abandonedCount;

        private int _workerErrorCount;

        private int _workerItemTimeoutCount;

        private CancellationTokenSource _workerCancellationTokenSource;

        private readonly CancellationTokenSource _queueDisposedCancellationTokenSource;

        private readonly ISerializer _serializer;

        private IQueueEventHandler<T> _eventHandler = NullQueueEventHandler<T>.Instance;

        public InMemoryQueue(
            int retries = 2, 
            TimeSpan? retryDelay = null, 
            int[] retryMultipliers = null, 
            TimeSpan? workItemTimeout = null, 
            string statName = null, 
            ISerializer serializer = null, 
            IQueueEventHandler<T> eventHandler = null)
        {
            this.QueueId = Guid.NewGuid().ToString("N");
            this.QueueSizeStatName = statName;
            this._retries = retries;
            if (retryDelay.HasValue)
            {
                this._retryDelay = retryDelay.Value;
            }

            if (retryMultipliers != null)
            {
                this._retryMultipliers = retryMultipliers;
            }

            if (workItemTimeout.HasValue)
            {
                this._workItemTimeout = workItemTimeout.Value;
            }

            this._serializer = serializer ?? new JsonNetSerializer();

            if (eventHandler != null)
            {
                this._eventHandler = eventHandler;
            }

            this._queueDisposedCancellationTokenSource = new CancellationTokenSource();
            TaskHelper.RunPeriodic(
                this.DoMaintenance, 
                this._workItemTimeout > TimeSpan.FromSeconds(1) ? this._workItemTimeout.Min(TimeSpan.FromMinutes(1)) : TimeSpan.FromSeconds(1), 
                this._queueDisposedCancellationTokenSource.Token, 
                TimeSpan.FromMilliseconds(100));
        }

        public long GetQueueCount()
        {
            return this._queue.Count;
        }

        public long GetWorkingCount()
        {
            return this._dequeued.Count;
        }

        public long GetDeadletterCount()
        {
            return this._deadletterQueue.Count;
        }

        public long EnqueuedCount
        {
            get
            {
                return this._enqueuedCount;
            }
        }

        public long DequeuedCount
        {
            get
            {
                return this._dequeuedCount;
            }
        }

        public long CompletedCount
        {
            get
            {
                return this._completedCount;
            }
        }

        public long AbandonedCount
        {
            get
            {
                return this._abandonedCount;
            }
        }

        public long WorkerErrorCount
        {
            get
            {
                return this._workerErrorCount;
            }
        }

        public long WorkItemTimeoutCount
        {
            get
            {
                return this._workerItemTimeoutCount;
            }
        }

        public string QueueId { get; private set; }

        protected string QueueSizeStatName { get; set; }

        ISerializer IHaveSerializer.Serializer
        {
            get
            {
                return this._serializer;
            }
        }

        public string Enqueue(T data)
        {
            string id = Guid.NewGuid().ToString("N");
            Log.Trace().Message("Queue {0} enqueue item: {1}", typeof(T).Name, id).Write();
            if (!this.EventHandler.BeforeEnqueue(this, data))
            {
                return null;
            }

            var info = new QueueInfo<T> { Data = data, Id = id };
            this._queue.Enqueue(info);
            Log.Trace().Message("Enqueue: Set Event").Write();
            this._autoEvent.Set();
            Interlocked.Increment(ref this._enqueuedCount);
            this.UpdateStats();

            this.EventHandler.AfterEnqueue(this, id, data);
            Log.Trace().Message("Enqueue done").Write();

            return id;
        }

        public void StartWorking(Action<QueueEntry<T>> handler, bool autoComplete = false)
        {
            if (handler == null)
            {
                throw new ArgumentNullException("handler");
            }

            Log.Trace().Message("Queue {0} start working", typeof(T).Name).Write();
            this._workerAction = handler;
            this._workerAutoComplete = autoComplete;
            if (this._workerCancellationTokenSource != null)
            {
                return;
            }

            this._workerCancellationTokenSource = new CancellationTokenSource();
            Task.Factory.StartNew(() => this.WorkerLoop(this._workerCancellationTokenSource.Token));
        }

        public void StopWorking()
        {
            Log.Trace().Message("Queue {0} stop working", typeof(T).Name).Write();
            if (this._workerCancellationTokenSource != null)
            {
                this._workerCancellationTokenSource.Cancel();
            }

            this._workerCancellationTokenSource = null;
            this._workerAction = null;
        }

        public QueueEntry<T> Dequeue(TimeSpan? timeout = null)
        {
            Log.Trace().Message("Queue {0} dequeued item", typeof(T).Name).Write();
            if (!timeout.HasValue)
            {
                timeout = TimeSpan.FromSeconds(30);
            }

            Log.Trace().Message("Queue count: {0}", this._queue.Count).Write();
            if (this._queue.Count == 0)
            {
                this._autoEvent.WaitOne(timeout.Value);
            }

            if (this._queue.Count == 0)
            {
                return null;
            }

            this._autoEvent.Reset();
            Log.Trace().Message("Dequeue: Attempt").Write();
            QueueInfo<T> info;
            if (!this._queue.TryDequeue(out info) || info == null)
            {
                return null;
            }

            Log.Trace().Message("Dequeue: Got Item").Write();
            this.EventHandler.OnDequeue(this, info.Id, info.Data);
            Interlocked.Increment(ref this._dequeuedCount);

            info.Attempts++;
            info.TimeDequeued = DateTime.Now;

            if (!this._dequeued.TryAdd(info.Id, info))
            {
                throw new ApplicationException("Unable to add item to the dequeued list.");
            }

            this.UpdateStats();
            return new QueueEntry<T>(info.Id, info.Data, this);
        }

        public void Complete(string id)
        {
            Log.Trace().Message("Queue {0} complete item: {1}", typeof(T).Name, id).Write();
            this.EventHandler.OnComplete(this, id);

            QueueInfo<T> info = null;
            if (!this._dequeued.TryRemove(id, out info) || info == null)
            {
                throw new ApplicationException("Unable to remove item from the dequeued list.");
            }

            Interlocked.Increment(ref this._completedCount);
            this.UpdateStats();
            Log.Trace().Message("Complete done: {0}", id).Write();
        }

        public void Abandon(string id)
        {
            Log.Trace().Message("Queue {0} abandon item: {1}", typeof(T).Name, id).Write();

            this.EventHandler.OnAbandon(this, id);
            QueueInfo<T> info;
            if (!this._dequeued.TryRemove(id, out info) || info == null)
            {
                throw new ApplicationException("Unable to remove item from the dequeued list.");
            }

            Interlocked.Increment(ref this._abandonedCount);
            if (info.Attempts < this._retries + 1)
            {
                if (this._retryDelay > TimeSpan.Zero)
                {
                    Log.Trace().Message("Adding item to wait list for future retry: {0}", id).Write();
                    Task.Factory.StartNewDelayed(this.GetRetryDelay(info.Attempts), () => this.Retry(info));
                }
                else
                {
                    Log.Trace().Message("Adding item back to queue for retry: {0}", id).Write();
                    this.Retry(info);
                }
            }
            else
            {
                Log.Trace().Message("Exceeded retry limit moving to deadletter: {0}", id).Write();
                this._deadletterQueue.Enqueue(info);
            }

            this.UpdateStats();
            Log.Trace().Message("Abondon complete: {0}", id).Write();
        }

        private void Retry(QueueInfo<T> info)
        {
            this._queue.Enqueue(info);
            this._autoEvent.Set();
        }

        private int GetRetryDelay(int attempts)
        {
            int maxMultiplier = this._retryMultipliers.Length > 0 ? this._retryMultipliers.Last() : 1;
            int multiplier = attempts <= this._retryMultipliers.Length ? this._retryMultipliers[attempts - 1] : maxMultiplier;
            return (int)(this._retryDelay.TotalMilliseconds * multiplier);
        }

        public IEnumerable<T> GetDeadletterItems()
        {
            return this._deadletterQueue.Select(i => i.Data);
        }

        public IQueueEventHandler<T> EventHandler
        {
            get
            {
                return this._eventHandler;
            }

            set
            {
                this._eventHandler = value ?? NullQueueEventHandler<T>.Instance;
            }
        }

        public void DeleteQueue()
        {
            Log.Trace().Message("Deleting queue: {0}", typeof(T).Name).Write();

            // _queue.Clear();
            // _deadletterQueue.Clear();
            this._dequeued.Clear();
            this._enqueuedCount = 0;
            this._dequeuedCount = 0;
            this._completedCount = 0;
            this._abandonedCount = 0;
            this._workerErrorCount = 0;
            this.UpdateStats();
        }

        private Task WorkerLoop(CancellationToken token)
        {
            Log.Trace().Message("WorkerLoop Start {0}", typeof(T).Name).Write();
            while (!token.IsCancellationRequested)
            {
                if (this._queue.Count == 0 || this._workerAction == null)
                {
                    this._autoEvent.WaitOne(TimeSpan.FromMilliseconds(250));
                }

                Log.Trace().Message("WorkerLoop Signaled {0}", typeof(T).Name).Write();
                QueueEntry<T> queueEntry = null;
                try
                {
                    queueEntry = this.Dequeue(TimeSpan.Zero);
                }
                catch (TimeoutException)
                {
                }

                if (queueEntry == null || this._workerAction == null)
                {
                    return TaskHelper.Completed();
                }

                try
                {
                    this._workerAction(queueEntry);
                    if (this._workerAutoComplete)
                    {
                        queueEntry.Complete();
                    }
                }
                catch (Exception ex)
                {
                    Log.Error().Exception(ex).Message("Worker error: {0}", ex.Message).Write();
                    queueEntry.Abandon();
                    Interlocked.Increment(ref this._workerErrorCount);
                }
            }

            return TaskHelper.Completed();
        }

        private void UpdateStats()
        {
            // if (_metrics != null && !String.IsNullOrEmpty(QueueSizeStatName))
            // _metrics.Gauge(QueueSizeStatName, GetQueueCount());
        }

        private Task DoMaintenance()
        {
            Log.Trace().Message("DoMaintenance {0}", typeof(T).Name).Write();

            foreach (var item in this._dequeued.Where(kvp => DateTime.Now.Subtract(kvp.Value.TimeDequeued).Milliseconds > this._workItemTimeout.TotalMilliseconds))
            {
                Log.Trace().Message("DoMaintenance Abandon: {0}", item.Key).Write();
                this.Abandon(item.Key);
                Interlocked.Increment(ref this._workerItemTimeoutCount);
            }

            return TaskHelper.Completed();
        }

        public void Dispose()
        {
            Log.Trace().Message("Queue {0} dispose", typeof(T).Name).Write();
            this.StopWorking();
            if (this._queueDisposedCancellationTokenSource != null)
            {
                this._queueDisposedCancellationTokenSource.Cancel();
            }
        }

        private class QueueInfo<TData>
        {
            public TData Data { get; set; }

            public string Id { get; set; }

            public int Attempts { get; set; }

            public DateTime TimeDequeued { get; set; }
        }
    }
}