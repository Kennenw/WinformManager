using BHX.Repository.Entities;
using BHX.Services.Auth;
using BHX.Services.Product;
using BHX.Services.Shop;
using BHX.Services.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BHX.Presentation
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Cấu hình DI
            var services = new ServiceCollection();
            services.AddDbContext<CybersoftMarketplaceContext>(options =>
            {
                options.UseSqlServer("Server=103.97.125.206,1433;Database=CybersoftMarketplace;User Id=khaicybersoft;Password=Cybersoft2109@;TrustServerCertificate=True;");
            });
            services.AddScoped<ProductServices>();
            services.AddScoped<UserServices>();
            services.AddScoped<AuthServices>();
            services.AddScoped<ShopServices>();
            services.AddScoped<Shop>();
            services.AddScoped<Home>();
            services.AddScoped<Products>();
            services.AddScoped<Users>();

            // Cấu hình WinForms
            ApplicationConfiguration.Initialize();

            using (ServiceProvider provider = services.BuildServiceProvider())
            {
                var home = provider.GetRequiredService<Home>();
                Application.Run(home);
            }
        }
    }
}