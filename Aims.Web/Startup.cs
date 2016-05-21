#region References

using Aims.Web;
using Microsoft.Owin;

#endregion

[assembly: OwinStartup(typeof (Startup))]

namespace Aims.Web
{
    #region References

    using Owin;

    #endregion

    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            AppBuilder.Build(app);
        }
    }
}