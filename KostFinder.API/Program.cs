using System.Text;
using System.Text.Json.Serialization;
using FluentValidation;
using Hangfire;
using Hangfire.Storage.SQLite;
using KostFinder.API.Filters;
using KostFinder.API.Middlewares;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.DTOs.Offices;
using KostFinder.Application.DTOs.Rooms;
using KostFinder.Application.DTOs.Users;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Application.Mappings;
using KostFinder.Application.Services;
using KostFinder.Application.Validators.Auth;
using KostFinder.Application.Validators.Facilities;
using KostFinder.Application.Validators.Kosts;
using KostFinder.Application.Validators.Offices;
using KostFinder.Application.Validators.Rooms;
using KostFinder.Application.Validators.Users;
using KostFinder.Infrastructure;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Persistence.Seeders;
using KostFinder.Infrastructure.Repositories;
using KostFinder.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Application Layer Registrations (Manual Registration)
builder.Services.AddAutoMapper(
    typeof(AuthMappingProfile),
    typeof(KostMappingProfile),
    typeof(RoomMappingProfile),
    typeof(UserMappingProfile),
    typeof(OfficeMappingProfile)
);
builder.Services.AddScoped<IValidator<LoginRequestDto>, LoginRequestDtoValidator>();
builder.Services.AddScoped<IValidator<RefreshTokenRequestDto>, RefreshTokenRequestDtoValidator>();
builder.Services.AddScoped<IValidator<RevokeTokenRequestDto>, RevokeTokenRequestDtoValidator>();
builder.Services.AddScoped<IValidator<CreateKostRequestDto>, CreateKostRequestDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateKostRequestDto>, UpdateKostRequestDtoValidator>();
builder.Services.AddScoped<
    IValidator<UpdateKostStatusRequestDto>,
    UpdateKostStatusRequestDtoValidator
>();
builder.Services.AddScoped<IValidator<KostFilterQueryDto>, KostFilterQueryDtoValidator>();
builder.Services.AddScoped<
    IValidator<ManageKostFilterQueryDto>,
    ManageKostFilterQueryDtoValidator
>();
builder.Services.AddScoped<IValidator<CreateRoomRequestDto>, CreateRoomRequestDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateRoomRequestDto>, UpdateRoomRequestDtoValidator>();
builder.Services.AddScoped<
    IValidator<UpdateRoomAvailabilityRequestDto>,
    UpdateRoomAvailabilityRequestDtoValidator
>();
builder.Services.AddScoped<IValidator<CreateUserRequestDto>, CreateUserRequestDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateUserRequestDto>, UpdateUserRequestDtoValidator>();
builder.Services.AddScoped<
    IValidator<UpdateUserRoleRequestDto>,
    UpdateUserRoleRequestDtoValidator
>();
builder.Services.AddScoped<IValidator<CreateFacilityDto>, CreateFacilityDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateFacilityDto>, UpdateFacilityDtoValidator>();
builder.Services.AddScoped<IValidator<CreateOfficeRequestDto>, CreateOfficeRequestDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateOfficeRequestDto>, UpdateOfficeRequestDtoValidator>();
builder.Services.AddScoped<IKostService, KostService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IOfficeService, OfficeService>();

// 2. Infrastructure Layer Registrations
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder
    .Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
    {
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequiredLength = 6;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IdentityDataSeeder>();
builder.Services.AddScoped<FacilityDataSeeder>();
builder.Services.AddScoped<OfficeDataSeeder>();
builder.Services.AddScoped<KostDataSeeder>();
builder.Services.AddScoped<ReviewDataSeeder>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IKostRepository, KostRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IOfficeRepository, OfficeRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// 3. Configure JWT Authentication
var jwtOptions =
    builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
builder
    .Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtOptions.SecretKey)
            ),
            ValidateIssuer = !string.IsNullOrWhiteSpace(jwtOptions.Issuer),
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = !string.IsNullOrWhiteSpace(jwtOptions.Audience),
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

// 4. Add controllers & exception handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder
    .Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// 5. Configure Swagger/OpenAPI with JWT Bearer support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Title = "KostFinder API",
            Version = "v1",
            Description =
                "API for KostFinder with Role-based Microsoft Identity Authentication (Admin, HumanResources, KostOwner).",
        }
    );

    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter JWT Bearer token.",
        }
    );

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer",
                    },
                },
                Array.Empty<string>()
            },
        }
    );

    var xmlDocumentationPath = Path.Combine(AppContext.BaseDirectory, "KostFinder.API.xml");
    if (File.Exists(xmlDocumentationPath))
        options.IncludeXmlComments(xmlDocumentationPath, true);
});

builder.Services.AddInfrastructure(builder.Configuration);

// 5. Hangfire Background Job Processing (dedicated SQLite DB to prevent database file locks)
var hangfireConnectionString =
    builder.Configuration.GetConnectionString("HangfireConnection") ?? "Data Source=hangfire.db";

builder.Services.AddHangfire(configuration =>
    configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSQLiteStorage(hangfireConnectionString)
);

builder.Services.AddHangfireServer(options =>
{
    options.WorkerCount = 2;
});

var app = builder.Build();

// 6. Seed initial Identity Roles and Admin User
using (var scope = app.Services.CreateScope())
{
    var identitySeeder = scope.ServiceProvider.GetRequiredService<IdentityDataSeeder>();
    await identitySeeder.SeedAsync();

    var facilitySeeder = scope.ServiceProvider.GetRequiredService<FacilityDataSeeder>();
    await facilitySeeder.SeedAsync();

    var officeSeeder = scope.ServiceProvider.GetRequiredService<OfficeDataSeeder>();
    await officeSeeder.SeedAsync();

    var kostSeeder = scope.ServiceProvider.GetRequiredService<KostDataSeeder>();
    await kostSeeder.SeedAsync();

    var reviewSeeder = scope.ServiceProvider.GetRequiredService<ReviewDataSeeder>();
    await reviewSeeder.SeedAsync();
}

// 7. Configure HTTP pipeline
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var storageRootPath =
    app.Configuration.GetValue<string>($"{FileStorageOptions.SectionName}:RootPath")
    ?? FileStorageOptions.DefaultRootPath;
var storageRequestPath =
    app.Configuration.GetValue<string>($"{FileStorageOptions.SectionName}:RequestPath")
    ?? FileStorageOptions.DefaultRequestPath;

var imagesPath = Path.IsPathRooted(storageRootPath)
    ? storageRootPath
    : Path.Combine(app.Environment.ContentRootPath, storageRootPath);

Directory.CreateDirectory(imagesPath);

app.UseStaticFiles(
    new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(imagesPath),
        RequestPath = "/" + storageRequestPath.Trim('/'),
    }
);

app.UseCors();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Hangfire Dashboard (secured via authorization filter)
app.UseHangfireDashboard(
    "/hangfire",
    new DashboardOptions
    {
        Authorization = [new HangfireDashboardAuthorizationFilter(app.Environment)],
    }
);

// Schedule recurring cron jobs
var tempCleanupCron =
    builder.Configuration.GetValue<string>(
        $"{FileStorageOptions.SectionName}:TempCleanupCronExpression"
    ) ?? FileStorageOptions.DefaultTempCleanupCronExpression;

TimeZoneInfo cleanupTimeZone;
try
{
    cleanupTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
}
catch (TimeZoneNotFoundException)
{
    try
    {
        cleanupTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Jakarta");
    }
    catch (TimeZoneNotFoundException)
    {
        cleanupTimeZone = TimeZoneInfo.Utc;
    }
}

RecurringJob.AddOrUpdate<IFileStorageService>(
    recurringJobId: "cleanup-temporary-storage",
    methodCall: service => service.CleanupExpiredTempFilesAsync(null, CancellationToken.None),
    cronExpression: tempCleanupCron,
    options: new RecurringJobOptions { TimeZone = cleanupTimeZone }
);

app.Run();

/// <summary>
///     Entry point of the API host. Declared as a partial class so integration tests can boot it
///     through <c>WebApplicationFactory&lt;Program&gt;</c>.
/// </summary>
public partial class Program { }
