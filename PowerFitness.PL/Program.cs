using PowerFitness.BLL.Services.Classes;
using PowerFitness.BLL.Services.Interfaces;
using PowerFitness.DAL.Data.Contexts;
using PowerFitness.DAL.Repositories.Classes;
using PowerFitness.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace PowerFitness.PL
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<PowerFitnessDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IBookingRepository, BookingRepository>();
            builder.Services.AddScoped<IPlanService, PlanService>();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<PowerFitnessDbContext>();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();
                var seedPath = Path.Combine(env.WebRootPath, "Files");
                await db.Database.EnsureCreatedAsync();
                await PowerFitnessDataSeeding.SeedAsync(db, seedPath, logger);
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.MapStaticAssets();
            app.UseRouting();
            app.UseAuthorization();
            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Plan}/{action=Index}/{id?}");

            await app.RunAsync();
        }
    }
}
