namespace Aims.Web
{
    #region References

    using System.Data.Entity;
    using Aims.Areas.ModProject.ViewModels;
    using Controllers;
    using Queues;
    using SimpleInjector;
    using SimpleInjector.Packaging;
    using ViewModel;
    using Aims.Models;
    #endregion

    public class Bootstrapper : IPackage
    {
        public void RegisterServices(Container container)
        {
            // Register more auxilliari intefaces
            container.Register<IProjectSecurityRepository, ProjectSecurityRepository>(Lifestyle.Singleton); //Todo: Remove this
            container.Register<IProjectListRepository, ProjectListRepository>(Lifestyle.Singleton);
            container.Register<ISecurityManager, SecurityManager>(Lifestyle.Singleton);

            // Register main data context
            container.Register<DbContext, AimsDataContext>(Lifestyle.Singleton);

            // Check the usage in Empty Controller
            container.Register<IQueue<ProjectCommand>>(() => new InMemoryQueue<ProjectCommand>(), Lifestyle.Scoped);
            
        }
    }
}