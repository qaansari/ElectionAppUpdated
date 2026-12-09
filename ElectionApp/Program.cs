using Blazored.LocalStorage;
using ElectionApp.Helpers;
using ElectionApp.Helpers.Interfaces;
using ElectionApp.Helpers.Services;
using ElectionApp.Models;
using Mapster;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using Radzen;
using Syncfusion.Blazor;
using System.Text;
using System.Text.Json.Serialization;

namespace ElectionApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorizationCore();
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession();
            builder.Services.AddMemoryCache();
            builder.Services.AddHttpClient("TranslationClient", client =>
            {
                var timeoutSeconds = builder.Configuration.GetValue<int>("Translation:TimeoutSeconds", 5);
                client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
            });
            builder.Services.AddScoped<ITranslationService, TranslationService>();
            builder.Services.AddRazorPages();
            builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            builder.Services.AddServerSideBlazor();
            builder.Services.AddBlazoredLocalStorage();
            builder.Services.AddScoped<CustomJwtService>();
            builder.Services.AddScoped<UserSessionService>();
            builder.Services.AddScoped<AuthenticationStateProvider, WebsiteAuthenticator>();
            builder.Services.AddScoped<IDashboardService, DashboardService>();
            builder.Services.AddScoped<IGeographyService, GeographyService>();
            builder.Services.AddSingleton<ElectionLiveUpdateService>();
            //Bearer
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            //define which claim requires to check
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            //store the value in appsettings.json
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Issuer"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });
            //CS
            builder.Services.AddDbContextFactory<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
                options.ConfigureWarnings(w =>
                    w.Ignore(RelationalEventId.PendingModelChangesWarning));
            }, ServiceLifetime.Scoped);
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("NewPolicy", builder =>
                builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());
            });
            //Json
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                options.JsonSerializerOptions.WriteIndented = true;
            });
            builder.Services.AddEndpointsApiExplorer();

            if (builder.Environment.IsStaging())
            {
                builder.WebHost.UseStaticWebAssets();
            }
            var loggerFactory = builder.Services.BuildServiceProvider()
    .GetRequiredService<ILoggerFactory>();
            // Mapster
            var typeAdapterConfig = TypeAdapterConfig.GlobalSettings;
            typeAdapterConfig.Scan(typeof(MappingProfile).Assembly);
            builder.Services.AddSingleton(typeAdapterConfig);
            builder.Services.AddMapster();
            //Radzen
            builder.Services.AddRadzenComponents();
            //Syncfusion
            builder.Services.AddSyncfusionBlazor();
            //Notification Helper
            builder.Services.AddScoped<NotificationHelper>();
            //Syncfusion Registration
            var syncfusionKey = builder.Configuration["Syncfusion:LicenseKey"];
            if (!string.IsNullOrWhiteSpace(syncfusionKey))
            {
                Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(syncfusionKey);
            }
            var app = builder.Build();
            // Configure the HTTP request pipeline.
            //if (!app.Environment.IsDevelopment())
            //{
            //    app.UseExceptionHandler("/Error");
            //    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            //    app.UseHsts();
            //}
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthentication();



            app.UseRouting();
            app.UseCors("NewPolicy");
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapBlazorHub();
            });
            app.MapFallbackToPage("/_Host");
            app.Run();
        }
    }
}
