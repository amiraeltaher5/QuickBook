using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuickBookPro.Context;
using QuickBookPro.Models;
using QuickBookPro.Services;
using QuickBookPro.Services.BusinessServices;

namespace QuickBookPro
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<QuickBookDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("QuickBook")));

            builder.Services.AddIdentity<AppUser, IdentityRole>()
                .AddEntityFrameworkStores<QuickBookDbContext>();

            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession();

            builder.Services.AddScoped<IBookingService, BookingService>();
            builder.Services.AddScoped<IBookingHistoryService, BookingHistoryService>();

            // Business Services
            builder.Services.AddScoped<IDynamicPricingService, DynamicPricingService>();
            builder.Services.AddScoped<ICustomerLoyaltyService, CustomerLoyaltyService>();
            builder.Services.AddScoped<ISmartRescheduleService, SmartRescheduleService>();
            builder.Services.AddScoped<IRevenueService, RevenueService>();

            
            builder.Services.AddTransient<TransientLifetimeService>();
            builder.Services.AddScoped<ScopedLifetimeService>();
            builder.Services.AddSingleton<SingletonLifetimeService>();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();

            // Seed Roles
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider
                    .GetRequiredService<RoleManager<IdentityRole>>();

                string[] roles = { "Admin", "User" };

                foreach (var role in roles)
                {
                    if (!roleManager.RoleExistsAsync(role).Result)
                        roleManager.CreateAsync(new IdentityRole(role)).Wait();
                }
            }

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}