using Aims.Utility;

namespace Aims.Core
{
    #region References

    using Aims.Queues;
    using Mail;
    using Messaging;
    using Queues.Models;
    using RazorSharpEmail;
    using SimpleInjector;
    using SimpleInjector.Packaging;
    using Storage;

    #endregion

    public class Bootstrapper : IPackage
    {
        public void RegisterServices(Container container)
        {
            ServiceProvider.Current = container;
 
            container.RegisterSingleton<System.Web.Mvc.IDependencyResolver>(() => new SimpleInjectorCoreDependencyResolver(container));

            // Generic Entity repository
            container.Register(typeof (IEntityRepository<>), typeof (EntityRepository<>), Lifestyle.Singleton);

            // Currently use inmemory file storage. Later change to folder storage
            container.Register<IFileStorage>(() => new FolderFileStorage(@"\files"), Lifestyle.Singleton);

            container.Register<IQueue<MailMessage>>(() => new InMemoryQueue<MailMessage>(statName: "EmailsQueueSize"),
                Lifestyle.Singleton);
            container.Register<IQueue<StatusMessage>>(() => new InMemoryQueue<StatusMessage>(), Lifestyle.Singleton);
            container.Register<IQueue<MessageBusData>>(() => new InMemoryQueue<MessageBusData>(), Lifestyle.Singleton);

            // MessageBus registration. Used by jobs
            container.Register<IMessageBus, InMemoryMessageBus>(Lifestyle.Singleton);
            container.Register<IMessagePublisher>(container.GetInstance<IMessageBus>);
            container.Register<IMessageSubscriber>(container.GetInstance<IMessageBus>);

            // Email construction and sending
            container.Register<IEmailGenerator>(() => new RazorEmailGenerator(@"Mail\Templates"));
            container.Register<IMailer, Mailer>();
            container.Register<IMailSender>(() => new SmtpMailSender());

            // Logging
            container.Register<ILogger, ConsoleLogger>();

            // Register cache client to be used by repository
            container.Register<ICacheClient, InMemoryCacheClient>(Lifestyle.Singleton);
        }
    }
}