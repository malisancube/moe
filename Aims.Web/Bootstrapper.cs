namespace Aims.Web
{
    #region References

    using System.Data.Entity;
    using Models;
    using SimpleInjector;
    using SimpleInjector.Packaging;

    #endregion

    public class Bootstrapper : IPackage
    {
        public void RegisterServices(Container container)
        {
            // Register main data context
            container.Register<DbContext, AimsDataContext>(Lifestyle.Singleton);
        }
    }
}