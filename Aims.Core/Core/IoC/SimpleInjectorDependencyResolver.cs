using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web.Http.Dependencies;
using SimpleInjector;


namespace Aims.Core
{
    //public sealed class SimpleInjectorDependencyResolver
    //    : System.Web.Http.Dependencies.IDependencyResolver,
    //    System.Web.Mvc.IDependencyResolver
    //{
    //    private readonly Container container;

    //    public SimpleInjectorDependencyResolver(
    //        Container container)
    //    {
    //        this.container = container;
    //    }

    //    [DebuggerStepThrough]
    //    public IDependencyScope BeginScope()
    //    {
    //        return this;
    //    }

    //    [DebuggerStepThrough]
    //    public object GetService(Type serviceType)
    //    {
    //        return ((IServiceProvider)this.container)
    //            .GetService(serviceType);
    //    }

    //    [DebuggerStepThrough]
    //    public IEnumerable<object> GetServices(Type serviceType)
    //    {
    //        return this.container.GetAllInstances(serviceType);
    //    }

    //    IEnumerable<object> IDependencyScope.GetServices(Type serviceType)
    //    {
    //        Type collectionType = typeof(IEnumerable<>).MakeGenericType(serviceType);
    //        var services = (IEnumerable<object>)this.ServiceProvider.GetService(collectionType);
    //        return services ?? Enumerable.Empty<object>();
    //    }

    //    [DebuggerStepThrough]
    //    public void Dispose()
    //    {
    //    }
    //}
}