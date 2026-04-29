using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks.Dataflow;

namespace LiquorShop
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<Controllers.DAL.Context.AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
            });
            var app = builder.Build();
            app.MapControllerRoute(
                name:"default",
                pattern:"{controller=Home}/{action=Index}/{Id?}"

                );
            app.UseStaticFiles();

            app.Run();
        }
    }
}
