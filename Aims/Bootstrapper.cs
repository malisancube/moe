using System.Data.Entity;
using Aims.Models;
using SimpleInjector.Packaging;

namespace Aims
{
    public class Bootstrapper : IPackage
    {
        public void RegisterServices(SimpleInjector.Container container)
        {
            // Register main data context
            container.Register<DbContext, AimsDataContext>();
        }
    }
}