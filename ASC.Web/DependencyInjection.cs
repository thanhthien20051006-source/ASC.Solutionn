using ASC.DataAccess;
using ASC.DataAccess.Interfaces;
using ASC.Web.Configuration;
using ASC.Web.Data;
using ASC.Web.Data.Interfaces;
using ASC.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ASC.Web;

public static class DependencyInjection
{
    public static IServiceCollection AddMyDependencyGroup(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

        services.AddIdentity<IdentityUser, IdentityRole>((options) =>
            {
                options.SignIn.RequireConfirmedAccount = true;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        // DbContext for UnitOfWork/Repository
        services.AddScoped<DbContext, ApplicationDbContext>();

        services.AddDatabaseDeveloperPageExceptionFilter();

        services.AddOptions();
        services.Configure<ApplicationSettings>(configuration.GetSection("AppSettings"));

        services.AddDistributedMemoryCache();
        services.AddMemoryCache();

        services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(30);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
        });

        services.AddRazorPages();
        services.AddControllersWithViews();

        // Application services
        services.AddTransient<IEmailSender, AuthMessageSender>();
        services.AddTransient<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, AuthMessageSender>();
        services.AddTransient<ISmsSender, AuthMessageSender>();

        services.AddSingleton<IIdentitySeed, IdentitySeed>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<INavigationCacheOperations, NavigationCacheOperations>();

        return services;
    }
}
