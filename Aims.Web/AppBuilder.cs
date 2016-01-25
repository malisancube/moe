using Aims.Core;

namespace Aims.Web
{
    #region References

    using System;
    using System.Diagnostics;
    using System.Reflection;
    using System.Threading;
    using System.Web.Mvc;
    using Microsoft.Owin;
    using Owin;
    using SimpleInjector;
    using SimpleInjector.Integration.Web;
    using SimpleInjector.Integration.Web.Mvc;
    
    #endregion

    public static class AppBuilder
    {
        public static void Build(IAppBuilder app)
        {
            BuildWithContainer(app, CreateContainer());
        }

        public static void BuildWithContainer(IAppBuilder app, Container container)
        {
            if (container == null)
                throw new ArgumentNullException(nameof(container));
            DependencyResolver.SetResolver(new SimpleInjectorDependencyResolver(container));

            container.RegisterMvcIntegratedFilterProvider();
            container.RegisterMvcControllers();

            VerifyContainer(container);
            var context = new OwinContext(app.Properties);
            var token = context.Get<CancellationToken>("host.OnAppDisposing");
            if (true)
            {
                container.GetInstance<ILogger>().Info("Starting background processes...");
                //Task.Factory.StartNew(() => container.GetInstance<EventProjectsJob>().RunContinuousAsync(token: token), token, TaskCreationOptions.LongRunning, TaskScheduler.Default).IgnoreExceptions();
                //Task.Factory.StartNew(() => container.GetInstance<MailMessageJob>().RunContinuousAsync(token: token), token, TaskCreationOptions.LongRunning, TaskScheduler.Default).IgnoreExceptions();
                //Task.Factory.StartNew(() => container.GetInstance<EventNotificationsJob>().RunContinuousAsync(token: token), token, TaskCreationOptions.LongRunning, TaskScheduler.Default).IgnoreExceptions();
            }
        }

        public static Container CreateContainer()
        {
            var container = new Container();
            container.Options.AllowOverridingRegistrations = true;
            container.Options.DefaultScopedLifestyle = new WebRequestLifestyle();
            container.RegisterPackages();
            return container;
        }

        private static void VerifyContainer(Container container)
        {
            try
            {
                container.Verify();
            }
            catch (Exception ex)
            {
                var tempEx = ex;
                while (!(tempEx is ReflectionTypeLoadException))
                {
                    if (tempEx.InnerException == null)
                        break;
                    tempEx = tempEx.InnerException;
                }

                var typeLoadException = tempEx as ReflectionTypeLoadException;
                if (typeLoadException != null)
                {
                    foreach (var loaderEx in typeLoadException.LoaderExceptions)
                        Debug.WriteLine(loaderEx.Message);
                }

                Debug.WriteLine(ex.Message);
                throw;
            }
        }
    }

    internal class SimpleInjectorDependencyResolver : IDependencyResolver
    {
        private Container container;

        public SimpleInjectorDependencyResolver(Container container)
        {
            this.container = container;
        }
    }
}