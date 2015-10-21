namespace Aims.Core
{

    using Aims.Core.Mail;
    using Aims.Core.Queues.Models;
    using Aims.Messaging;
    using Aims.Models;
    using Aims.Queues;
    using Aims.Storage;
    using RazorSharpEmail;
    using System.Data.Entity;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;
    using SimpleInjector.Extensions;
    using SimpleInjector.Packaging;
    using System;
    using SimpleInjector;
    //using SimpleInjectorDependencyResolver = Aims.Core.SimpleInjectorDependencyResolver;

    public class Bootstrapper : IPackage
    {
        public void RegisterServices(SimpleInjector.Container container)
        {
            ServiceProvider.Current = container;
            //container.Register<System.Web.Http.Dependencies.IDependencyResolver>(() => new Core.SimpleInjectorDependencyResolver(container), Lifestyle.Singleton);

            // Generic Entity repository
            container.Register(typeof(IEntityRepository<>), typeof(EntityRepository<>));

            // Currently use inmemory file storage. Later change to folder storage
            container.Register<IFileStorage>(() => new InMemoryFileStorage(), Lifestyle.Singleton);

            container.Register<IQueue<MailMessage>>(() => new InMemoryQueue<MailMessage>(statName: "EmailsQueueSize"), Lifestyle.Singleton);
            container.Register<IQueue<StatusMessage>>(() => new InMemoryQueue<StatusMessage>(), Lifestyle.Singleton);
            container.Register<IQueue<MessageBusData>>(() => new InMemoryQueue<MessageBusData>(), Lifestyle.Singleton);

            // MessageBus registration. Used by jobs
            container.Register<IMessageBus, InMemoryMessageBus>(Lifestyle.Singleton);
            container.Register<IMessagePublisher>(container.GetInstance<IMessageBus>);
            container.Register<IMessageSubscriber>(container.GetInstance<IMessageBus>);

            // Email construction and sending
            container.Register<IEmailGenerator>(() => new RazorEmailGenerator(@"Mail\Templates"));
            container.Register<IMailer, Mailer>();
            container.Register<IMailSender>(() => new InMemoryMailSender());

            // Register cache client to be used by repository
            container.Register<ICacheClient, InMemoryCacheClient>(Lifestyle.Singleton);
        }
    }
}