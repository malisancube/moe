
namespace Aims.Messaging
{
    using System;

    public interface IMessageBus : IMessagePublisher, IMessageSubscriber, IDisposable
    {
    }
}