namespace Aims.Messaging
{
    #region References

    using System;

    #endregion

    public interface IMessageBus : IMessagePublisher, IMessageSubscriber, IDisposable
    {
    }
}