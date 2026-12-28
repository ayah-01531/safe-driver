using FluentValidation;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SafeDrive.API.Middleware;
using SafeDrive.API.Service;
using SafeDrive.Core.BackgroundJob;
using SafeDrive.Core.Interfaces;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Security;
using SafeDrive.Core.Service;
using SafeDrive.Core.Storage;
using SafeDrive.Core.Validators;
using SafeDrive.Infra.BackgroundJobs.Configuration;
using SafeDrive.Infra.BackgroundJobs.Jobs;
using SafeDrive.Infra.Data;
using SafeDrive.Infra.Repository;
using SafeDrive.Infra.Security;
using SafeDrive.Infra.Service;
using SafeDrive.Infra.Storage;
using System.Reflection.Metadata;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;



namespace SafeDrive.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();


            builder.Services.AddScoped<IAuthService, AuthService>();

            builder.Services.AddScoped<ICoachingSessionRepository, CoachingSessionRepository>();
            builder.Services.AddScoped<IDriverScoreHistoryRepository, DriverScoreHistoryRepository>();
            builder.Services.AddScoped<IDrivingEventRepository, DrivingEventRepository>();
            builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
            builder.Services.AddScoped<IRoleRepository, RoleRepository>();
            builder.Services.AddScoped<IScoreRuleRepository, ScoreRuleRepository>();
            builder.Services.AddScoped<ITripRepository, TripRepository>();
            builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
            builder.Services.AddScoped<IDashboardService, DashboardService>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
            builder.Services.AddScoped<IDriverRepository, DriverRepository>();

            builder.Services.AddScoped<ICoachingSessionService, CoachingSessionService>();
            builder.Services.AddScoped<IDriverScoreHistoryService, DriverScoreHistoryService>();
            builder.Services.AddScoped<IDrivingEventService, DrivingEventService>();
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddScoped<IRoleService, RoleService>();
            builder.Services.AddScoped<IScoreRuleService, ScoreRuleService>();
            builder.Services.AddScoped<ITripService, TripService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IImageService, LocalImageService>();
            builder.Services.AddScoped<IDriverService, DriverService>();
            builder.Services.AddScoped<IFileStorageService>(sp =>
                new FileStorageService(
                    sp.GetRequiredService<IWebHostEnvironment>().WebRootPath
                    ?? Path.Combine(
                        sp.GetRequiredService<IWebHostEnvironment>().ContentRootPath,
                        "wwwroot")));
            builder.Services.AddScoped<IVehicleService, VehicleService>();
            builder.Services.AddScoped<IImageService, LocalImageService>();

            builder.Services.AddScoped<ICurrentUser, CurrentUser>();
            builder.Services.AddSingleton<IScoreCalculator, ScoreCalculator>();

            builder.Services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
            builder.Services.AddSingleton<ITokenService, JwtTokenService>();

            builder.Services.AddScoped<IRecalculateScores, RecalculateScores>();
            builder.Services.AddScoped<ISendWeeklyDriverSummary, SendWeeklyDriverSummary>();

            builder.Services.AddHttpContextAccessor();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            var password = builder.Configuration["DatabasePassword"];

            if (!string.IsNullOrWhiteSpace(password))
            {
                connectionString = $"{connectionString?.TrimEnd(';')};Password={password}";
            }
            builder.Services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql(connectionString));
            builder.Services.AddControllers().AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

            builder.Services.AddValidatorsFromAssemblyContaining<UpdateVehicleValidator>();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new()
                {
                    Title = "Safe Drive API",
                    Version = "v1",
                    Description = "Safe Driving System API built with ASP.NET Core 10"
                });

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter JWT token only (Bearer prefix is added automatically)."
                });

                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
            });

            var jwt = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();
            builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
            builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme) // [Authorize] uses JWT by default
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ClockSkew = TimeSpan.FromMinutes(1), // default is 5 minutes!

                };
            });

            builder.Services.AddHangfire(config =>
            {
                config.UsePostgreSqlStorage(
                    options => options.UseNpgsqlConnection(connectionString),

                    new PostgreSqlStorageOptions
                    {
                        SchemaName = "hangfire",
                        PrepareSchemaIfNecessary = true
                    });
            });
            builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
            builder.Services.AddScoped<IEmailService, EmailService>();

            builder.Services.AddAuthorization();
            builder.Services.AddHangfireServer(options => options.WorkerCount = 1);
            builder.Services.AddCors(options => {
                options.AddPolicy("Angular", policy =>
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials());

            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Dalil Academy API v1");
                    options.RoutePrefix = string.Empty; // Swagger at root
                });
            }

            app.UseHttpsRedirection();
            app.UseCors("Angular");
            app.UseHangfireDashboard();
            app.UseRecurringJobs();
            app.UseExceptionHandler();
            app.UseStaticFiles();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}