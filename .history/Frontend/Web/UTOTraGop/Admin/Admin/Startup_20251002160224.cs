using Microsoft.Owin;
using Owin;

// Completely disable OWIN startup for testing
// [assembly: OwinStartupAttribute(typeof(Admin.Startup))]
namespace Admin
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // No authentication configuration
        }
    }
}
