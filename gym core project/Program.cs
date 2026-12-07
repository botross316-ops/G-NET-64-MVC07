
using gymmanagement.BLL;
using gymmanagement.BLL.Services.AttachmentService;
using gymmanagement.BLL.Services.Classes;
using gymmanagement.BLL.Services.interfaces;
using gymmanagement.DAL.Date.DataSeeding;
using gymmanagement.DAL.Date.DbcontextS;
using gymmanagement.DAL.Date.Models;
using gymmanagement.DAL.Repository;
using gymmanagement.DAL.Repository.Class;
using gymmanagement.DAL.Repository.Interface;
using GymManagementPL;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

public partial class Program
{
 public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();
        builder.Services.AddDbContext<Dbcontext_gym>(optoin=>
        {
            optoin.UseSqlServer( builder.Configuration.GetConnectionString("DefaultConnection"));
        });
        

        builder.Services.AddScoped(typeof(IGenericRepository<>), typeof( GenericRepository<>));

        builder.Services.AddScoped<MemberServices>();
        builder.Services.AddScoped<ITrainerServices, TrainerServices>();
        builder.Services.AddScoped<IMemberServices, MemberServices>();
        builder.Services.AddScoped<ISessionRepository,SessionRepository>();
        builder.Services.AddScoped<ISessionServices, SessionServices>();
        builder.Services.AddScoped<IAttachmentService, AttachmentService>();
        builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
        builder.Services.AddAutoMapper(x => x.AddProfile<MappingProfile>());
        builder.Services.AddScoped<IMembershipService, MembershipService>();
        builder.Services.AddScoped<IBookingService, BookingService>();
        builder.Services.AddScoped<
     gymmanagement.DAL.Repository.Interface.IUnitOfWork,
     gymmanagement.DAL.Repository.Class.UnitOfWork>();




        builder.Services.AddIdentity<ApplicationUser, IdentityRole>(Config =>
        {
            //Config.Password.RequiredLength = 6;
            //Config.Password.RequireLowercase = true;
            //Config.Password.RequireUppercase = true;
            Config.User.RequireUniqueEmail = true;
            Config.Lockout.MaxFailedAccessAttempts = 5;
            Config.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(2);

        }).AddEntityFrameworkStores<Dbcontext_gym>();




        var app = builder.Build();

        await app.MigrateAndSeedAsync();

        using var scope=app.Services.CreateScope();
        var dbContext= scope.ServiceProvider.GetRequiredService<Dbcontext_gym>();

        var Pending= await dbContext.Database.GetPendingMigrationsAsync();
        var logger=scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        if(Pending.Any())
        {
            logger.LogInformation(message: "Appling Pending Migration  ");
            await dbContext.Database.MigrateAsync();
        };

        var seedfilepath =  Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
        gymDataSeeding.SeedAsync( (Dbcontext_gym)dbContext, seedfilepath, logger);


        


        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthentication();

        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }
   
};