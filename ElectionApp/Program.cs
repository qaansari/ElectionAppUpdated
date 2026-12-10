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
            builder.Services.AddScoped<UserSessionService>();
            builder.Services.AddScoped<AuthenticationStateProvider, WebsiteAuthenticator>();
            builder.Services.AddScoped<IDashboardService, DashboardService>();
            builder.Services.AddScoped<IGeographyService, GeographyService>();
            builder.Services.AddScoped<IImportService, ImportService>();
            builder.Services.AddSingleton<ElectionLiveUpdateService>();
            builder.Services.AddScoped<ExportService>();
            builder.Services.AddScoped<CustomJwtService>();
            builder.Services.AddProblemDetails();
            builder.Services.AddHealthChecks();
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
            var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("NewPolicy", policy =>
                {
                    if (allowedOrigins.Length > 0)
                        policy.WithOrigins(allowedOrigins).AllowAnyMethod().AllowAnyHeader();
                    else
                        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
                });
            });
            //Api Client
            builder.Services.AddTransient<JwtAuthorizationHandler>();
            builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
            {
                var baseUrl = builder.Configuration["ApiSettings:BaseUrl"]
                    ?? throw new InvalidOperationException("ApiSettings:BaseUrl is not configured.");
                client.BaseAddress = new Uri(baseUrl);
            })
            .AddHttpMessageHandler<JwtAuthorizationHandler>();
            //Json
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                options.JsonSerializerOptions.WriteIndented = true;
            });
            builder.Services.AddTransient<JwtAuthorizationHandler>();

            builder.Services.AddHttpClient<IApiClient,ApiClient>(client =>
            {
                client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"]!);
            })
            .AddHttpMessageHandler<JwtAuthorizationHandler>();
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
            //Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthentication();

            app.UseRouting();
            app.UseCors("NewPolicy");
            app.UseAuthorization();
            app.MapHealthChecks("/health");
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
