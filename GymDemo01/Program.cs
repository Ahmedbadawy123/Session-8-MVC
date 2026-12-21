using GymDemo01.Contexts;
using GymSystemDemo;
using GymSystemDemo.DataSeeding;
using GymSystemDemo.Profiles;
using GymSystemDemo.Repositories.Classes;
using GymSystemDemo.Repositories.Interfaces;
using GymSystemDemo.Services.Classes;
using GymSystemDemo.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymDemo01
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container[DI].
            builder.Services.AddControllersWithViews();
            // Navigate ConnectionString -> AppSetting.Dev.json -> Configuration
            builder.Services.AddDbContext<GymDbContext>(options => 
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                //options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"]);
                //options.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnection"]);
            }); // Add DbContext To The Applocation Container.
           
            // Add Service IPlanRepository To Container [DI]
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped(typeof(IGenericRepository<>) , typeof(GenericRepository<>));




            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<IMembershipService, MembershipService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddScoped<IAnalyticalService, AnalyticalService>();



            builder.Services.AddAutoMapper(o => 
            {
                o.AddProfile(new MappingProfile()); // The Mapper Profile Class => MappingProfile => MemberMapping() in CTOR
            });


            var app = builder.Build();

            await app.MigarteAndSeed(); // Migrate And Seed The Database

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
