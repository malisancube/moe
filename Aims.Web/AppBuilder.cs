using Microsoft.Owin;
using Newtonsoft.Json;
using Owin;
using SimpleInjector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Mvc;
using Aims.Core;
using Newtonsoft.Json.Serialization;
using SimpleInjector.Integration.Web;
using SimpleInjector.Integration.Web.Mvc;

namespace Aims.Web
{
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
            Config = new HttpConfiguration();

            DependencyResolver.SetResolver(new SimpleInjectorDependencyResolver(container));

            container.RegisterMvcIntegratedFilterProvider();
            container.RegisterMvcControllers();

            VerifyContainer(container);
            var context = new OwinContext(app.Properties);
            var token = context.Get<CancellationToken>("host.OnAppDisposing");
            if (true)
            {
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

        public static HttpConfiguration Config { get; private set; }
    }

}