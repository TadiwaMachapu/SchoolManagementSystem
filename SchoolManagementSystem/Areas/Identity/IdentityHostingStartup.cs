using Microsoft.AspNetCore.Hosting;

[assembly: HostingStartup(typeof(SchoolManagementSystem.Areas.Identity.IdentityHostingStartup))]
namespace SchoolManagementSystem.Areas.Identity
{
    public class IdentityHostingStartup : IHostingStartup
    {
        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureServices((context, services) => {
            });
        }
    }
}


