using Aims.Core.Mail;
using Aims.Storage;
using Aims.Web;
using Microsoft.Owin;
using Owin;
using RazorSharpEmail;

[assembly: OwinStartup(typeof(Aims.Web.Startup))]
namespace Aims.Web
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            AppBuilder.Build(app);
        }
    }
}
