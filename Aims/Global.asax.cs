using Aims.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Web;
using System.Web.Helpers;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Aims.Core;
using SimpleInjector;

namespace Aims
{
    // Note: For instructions on enabling IIS6 or IIS7 classic mode, 
    // visit http://go.microsoft.com/?LinkId=9394801

  
        public class MvcApplication : System.Web.HttpApplication
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }

        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                "Course_default", // Route name
                "{controller}/{action}/{id}", // URL with parameters
                new { controller = "Home", action = "Index", id = UrlParameter.Optional }, // Parameter defaults
                new[] { "Aims.Controllers" }
                );

        }

        protected void Application_Start()
        {
            //Database.SetInitializer<AimsDataContext>(new AimsInitializer());
            //var container = CreateContainer();

            //container.Register<Core.Bootstrapper>();

            //container.RegisterMvcControllers(Assembly.GetExecutingAssembly());
            //// This is an extension method from the integration package as well.
            //container.RegisterMvcIntegratedFilterProvider();
            
            //container.Verify();
            //DependencyResolver.SetResolver(new SimpleInjectorDependencyResolver(container));


            Database.SetInitializer<AimsDataContext>(null); //to cater for changes

            AreaRegistration.RegisterAllAreas();

            RegisterGlobalFilters(GlobalFilters.Filters);
            RegisterRoutes(RouteTable.Routes);
            AntiForgeryConfig.UniqueClaimTypeIdentifier = ClaimTypes.NameIdentifier;
            // BundleConfig.RegisterBundles(BundleTable.Bundles);


            // BootstrapSupport.BootstrapBundleConfig.RegisterBundles(System.Web.Optimization.BundleTable.Bundles);
            // BootstrapMvcSample.ExampleLayoutsRouteConfig.RegisterRoutes(RouteTable.Routes);


        }

        public static Container CreateContainer()
        {
            var container = new Container();
            container.Options.AllowOverridingRegistrations = true;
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
                    {
                        break;
                    }
                    tempEx = tempEx.InnerException;
                }

                var typeLoadException = tempEx as ReflectionTypeLoadException;
                if (typeLoadException != null)
                {
                    foreach (var loaderEx in typeLoadException.LoaderExceptions)
                    {
                        Debug.WriteLine(loaderEx.Message);
                    }
                }

                Debug.WriteLine(ex.Message);
                throw;
            }
        }

    }
}