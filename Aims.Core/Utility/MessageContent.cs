namespace Aims.Core.Utility
{
    /// <summary>
    ///     The message content.
    /// </summary>
    internal class MessageContent
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="MessageContent" /> class.
        /// </summary>
        /// <param name="message">
        ///     The message.
        /// </param>
        public MessageContent(string message)
            : this(null, message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MessageContent" /> class.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <param name="message">
        ///     The message.
        /// </param>
        public MessageContent(string id, string message)
        {
            Id = id;
            Message = message;
        }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        public string Id { get; private set; }

        /// <summary>
        ///     Gets the message.
        /// </summary>
        public string Message { get; private set; }
    }
}