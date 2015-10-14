
namespace Aims.Messaging
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;

    public abstract class MessageBusBase : IMessagePublisher, IDisposable
    {
        private readonly List<DelayedMessage> _delayedMessages = new List<DelayedMessage>();

        private readonly Timer _maintenanceTimer;

        public MessageBusBase()
        {
            this._maintenanceTimer = new Timer(this.DoMaintenance, null, TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(500));
        }

        private readonly object _lock = new object();

        private void DoMaintenance(object state)
        {
            lock (this._lock)
            {
                foreach (DelayedMessage message in this._delayedMessages.Where(m => m.SendTime <= DateTime.Now).ToList())
                {
                    this._delayedMessages.Remove(message);
                    this.Publish(message.MessageType, message.Message);
                }
            }
        }

        public abstract void Publish(Type messageType, object message, TimeSpan? delay = null);

        protected void AddDelayedMessage(Type messageType, object message, TimeSpan delay)
        {
            if (message == null)
            {
                throw new ArgumentNullException("message");
            }

            lock (this._lock) this._delayedMessages.Add(new DelayedMessage { Message = message, MessageType = messageType, SendTime = DateTime.Now.Add(delay) });
        }

        protected class DelayedMessage
        {
            public DateTime SendTime { get; set; }

            public Type MessageType { get; set; }

            public object Message { get; set; }
        }

        public virtual void Dispose()
        {
            if (this._maintenanceTimer != null)
            {
                this._maintenanceTimer.Dispose();
            }
        }
    }
}