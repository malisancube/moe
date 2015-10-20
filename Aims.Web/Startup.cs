using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Aims.Web.Startup))]
namespace Aims.Web
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
