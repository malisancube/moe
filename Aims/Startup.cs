using Aims.Core.Mail;
using Aims.Storage;
using Microsoft.Owin;
using Owin;
using RazorSharpEmail;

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
