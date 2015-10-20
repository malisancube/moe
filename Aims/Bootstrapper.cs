using System.Data.Entity;
using Aims.Areas.ModProject.Models;
using Aims.Core;
using Aims.Models;
using SimpleInjector;
using SimpleInjector.Packaging;

namespace Aims.Web
{
    public class Bootstrapper : IPackage
    {
        public void RegisterServices(SimpleInjector.Container container)
        {
            // Register main data context
            container.Register<DbContext, AimsDataContext>(Lifestyle.Singleton);
        }
    }
}