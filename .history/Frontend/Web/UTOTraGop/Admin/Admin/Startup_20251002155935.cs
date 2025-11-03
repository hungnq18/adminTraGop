using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Admin.Startup))]
namespace Admin
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // Temporarily disable authentication for testing
            // ConfigureAuth(app);
        }
    }
}
