using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(UTOTraGop.Startup))]
namespace UTOTraGop
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
