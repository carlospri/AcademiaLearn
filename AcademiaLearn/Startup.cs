using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(AcademiaLearn.Startup))]
namespace AcademiaLearn
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
