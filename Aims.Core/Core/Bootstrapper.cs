//using System.Web.Mvc;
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
    using SimpleInjectorDependencyResolver = Aims.Core.SimpleInjectorDependencyResolver;

    public class Bootstrapper : IPackage
    {
        public void RegisterServices(SimpleInjector.Container container)
        {
            ServiceProvider.Current = container;
            //container.RegisterSingleton<System.Web.Http.Dependencies.IDependencyResolver>(() => new SimpleInjectorDependencyResolver(container));

            container.Register(typeof(IEntityRepository<>), typeof(EntityRepository<>));

            container.Register<ICacheClient, InMemoryCacheClient>();
            //container.Register<DbContext, AimsDataContext>();
        }
    }
}