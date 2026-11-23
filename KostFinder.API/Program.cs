using System.Text;
using System.Text.Json.Serialization;
using FluentValidation;
using KostFinder.API.Extensions;
using KostFinder.API.Middlewares;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.DTOs.Offices;
using KostFinder.Application.DTOs.Reviews;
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
using KostFinder.Application.Validators.Reviews;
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
    typeof(FacilityMappingProfile),
    typeof(KostMappingProfile),
    typeof(RoomMappingProfile),
    typeof(UserMappingProfile),
    typeof(OfficeMappingProfile)
);
builder.Services.AddScoped<IValidator<LoginRequestDto>, LoginRequestDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateProfileRequestDto>, UpdateProfileRequestDtoValidator>();
builder.Services.AddScoped<IValidator<ChangePasswordRequestDto>, ChangePasswordRequestDtoValidator>();
builder.Services.AddScoped<IValidator<CreateKostRequestDto>, CreateKostRequestDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateKostRequestDto>, UpdateKostRequestDtoValidator>();
builder.Services.AddScoped<
    IValidator<UpdateKostStatusRequestDto>,
    UpdateKostStatusRequestDtoValidator
>();
builder.Services.AddScoped<
    IValidator<UpdateKostRecommendationRequestDto>,
    UpdateKostRecommendationRequestDtoValidator
>();
builder.Services.AddScoped<
    IValidator<AssignKostOwnerRequestDto>,
    AssignKostOwnerRequestDtoValidator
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
builder.Services.AddScoped<IValidator<FacilityQueryDto>, FacilityQueryDtoValidator>();
builder.Services.AddScoped<IValidator<CreateOfficeRequestDto>, CreateOfficeRequestDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateOfficeRequestDto>, UpdateOfficeRequestDtoValidator>();
builder.Services.AddScoped<IValidator<CreateReviewRequestDto>, CreateReviewRequestDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateReviewRequestDto>, UpdateReviewRequestDtoValidator>();
builder.Services.AddScoped<IValidator<ReviewQueryDto>, ReviewQueryDtoValidator>();
builder.Services.AddScoped<IValidator<KostReviewQueryDto>, KostReviewQueryDtoValidator>();
builder.Services.AddScoped<IKostService, KostService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IOfficeService, OfficeService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IFacilityService, FacilityService>();
builder.Services.AddScoped<IAdminDashboardService, AdminDashboardService>();
builder.Services.AddScoped<IHrDashboardService, HrDashboardService>();
builder.Services.AddScoped<IOwnerDashboardService, OwnerDashboardService>();

// 2. Infrastructure Layer Registrations
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
builder.Services.Configure<AuthCookieOptions>(builder.Configuration.GetSection(AuthCookieOptions.SectionName));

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
builder.Services.AddScoped<JsonDataSeeder>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IKostRepository, KostRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IOfficeRepository, OfficeRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// KostDataSeeder downloads its seed photos before uploading them through IFileStorageService.
builder.Services.AddHttpClient();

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
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
if (allowedOrigins.Length == 0)
    throw new InvalidOperationException("Cors:AllowedOrigins must contain at least one allowed origin.");

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// 4. Add controllers & exception handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder
    .Services.AddControllers()
    .AddJsonOptions(options => { options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()); });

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
                "API for KostFinder with Role-based Microsoft Identity Authentication (Admin, HumanResources, KostOwner)."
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
            Description = "Enter JWT Bearer token."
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
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        }
    );

    var xmlDocumentationPath = Path.Combine(AppContext.BaseDirectory, "KostFinder.API.xml");
    if (File.Exists(xmlDocumentationPath))
        options.IncludeXmlComments(xmlDocumentationPath, true);

    var applicationXmlDocumentationPath = Path.Combine(
        AppContext.BaseDirectory,
        "KostFinder.Application.xml"
    );
    if (File.Exists(applicationXmlDocumentationPath))
        options.IncludeXmlComments(applicationXmlDocumentationPath, true);
});

builder.Services.AddInfrastructure(builder.Configuration);

if (builder.Configuration.GetValue("Hangfire:Enabled", true))
    builder.Services.AddHangfireServices(builder.Configuration);

var app = builder.Build();

// 6. Prepare the database, then seed initial data unless Seeding:Enabled is false. Facility and
//    office master data is shared; the remaining seeders come from exactly one source, selected
//    by Seeding:UseJson (never both).
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var database = services.GetRequiredService<AppDbContext>();
    if (database.Database.IsRelational())
        await database.Database.MigrateAsync();
    else
        await database.Database.EnsureCreatedAsync();

    if (builder.Configuration.GetValue("Seeding:Enabled", true))
    {
        var useJson = builder.Configuration.GetValue<bool>("Seeding:UseJson");
        services.GetRequiredService<ILogger<Program>>()
            .LogInformation("Seeding source: {Source}", useJson ? "Json" : "Code");

        await services.GetRequiredService<FacilityDataSeeder>().SeedAsync();
        await services.GetRequiredService<OfficeDataSeeder>().SeedAsync();

        if (useJson)
        {
            var jsonRoot = SeedRootResolver.Resolve(
                builder.Configuration.GetValue<string>("Seeding:JsonRoot")
                ?? "KostFinder.Infrastructure/Persistence/Seeders",
                builder.Environment.ContentRootPath);

            await services.GetRequiredService<JsonDataSeeder>().SeedAsync(jsonRoot);
        }
        else
        {
            await services.GetRequiredService<IdentityDataSeeder>().SeedAsync();
            await services.GetRequiredService<KostDataSeeder>().SeedAsync();
            await services.GetRequiredService<ReviewDataSeeder>().SeedAsync();
        }
    }
}

// 7. Configure HTTP pipeline
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

var storageRootPath =
    app.Configuration.GetValue<string>($"{FileStorageOptions.SectionName}:RootPath")
    ?? FileStorageOptions.Defaults.RootPath;
var storageRequestPath =
    app.Configuration.GetValue<string>($"{FileStorageOptions.SectionName}:RequestPath")
    ?? FileStorageOptions.Defaults.RequestPath;

var imagesPath = Path.IsPathRooted(storageRootPath)
    ? storageRootPath
    : Path.Combine(app.Environment.ContentRootPath, storageRootPath);

Directory.CreateDirectory(imagesPath);

app.UseStaticFiles(
    new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(imagesPath),
        RequestPath = "/" + storageRequestPath.Trim('/')
    }
);

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

if (app.Configuration.GetValue("Hangfire:Enabled", true))
    app.UseHangfireWithRecurringJobs();

app.Run();

// ReSharper disable once ClassNeverInstantiated.Global
public partial class Program;
