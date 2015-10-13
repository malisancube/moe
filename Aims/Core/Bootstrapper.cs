using System.Web.Mvc;
using Aims.Models;

namespace Aims.Core
{
    using System.Data.Entity;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;
    using SimpleInjector.Extensions;
    using SimpleInjector.Packaging;

    using System;
    using SimpleInjector;

    public class Bootstrapper : IPackage
    {
        public void RegisterServices(SimpleInjector.Container container)
        {
            ServiceProvider.Current = container;
            container.RegisterSingleton<IDependencyResolver>(() => new SimpleInjectorDependencyResolver(container));

            container.Register(typeof(IEntityRepository<>), typeof(EntityRepository<>));

            container.Register<ICacheClient, InMemoryCacheClient>();
            container.Register<DbContext, AimsDataContext>();
        }
    }
}