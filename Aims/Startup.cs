using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Aims.Startup))]
namespace Aims
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            AppBuilder.Build(app);
        }
    }
}
