using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
// ADD THIS using statement for FormOptions
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using QuestPDF.Infrastructure;
using RtcWebApi.Areas.Assignment.Services;
using RtcWebApi.Areas.Auth.Filters;
using RtcWebApi.Areas.Auth.Models;
using RtcWebApi.Areas.Auth.Services;
using RtcWebApi.Areas.Certificate.Services;
using RtcWebApi.Areas.CourseMaterial.Services;

using RtcWebApi.Data;
using System.Text;

// Set QuestPDF license
QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
// CLI: dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\Local;Database=RtcWebApi2;Trusted_Connection=True;"

// Add services
builder.Services.AddScoped<ICertificateService, CertificateService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
builder.Services.AddScoped<ICourseMaterialService, CourseMaterialService>();
builder.Services.AddScoped<IFileStorageService, FileStorageService>();

// Add services to the container
builder.Services.AddControllersWithViews();

// NEW: Configure FormOptions to increase the multipart body length limit for file uploads
builder.Services.Configure<FormOptions>(options =>
{
    // Set the limit to 104,857,600 bytes = 100 MB
    options.MultipartBodyLengthLimit = 104857600;
});

// NEW: Configure Kestrel to increase the max request body size
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = 104857600; // 100 MB
});

builder.Services.AddEndpointsApiExplorer();

// Configure OpenAPI/Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "RTC Web API - Unified System",
        Version = "v1",
        Description = "Complete API for RTC Web Application including Teacher Activity Management System",
        Contact = new OpenApiContact
        {
            Name = "RTC Development Team",
            Email = "dev@rtc.edu"
        }
    });

    // Add separate document for Core API
    c.SwaggerDoc("core-api", new OpenApiInfo
    {
        Title = "Core API - Authentication & User Management",
        Version = "v1",
        Description = "Core authentication and user management endpoints",
        Contact = new OpenApiContact
        {
            Name = "RTC Development Team",
            Email = "dev@rtc.edu"
        }
    });

    c.AddServer(new OpenApiServer
    {
        Url = "https://localhost:7181",
        Description = "Development Server"
    });

    // Define API groups for better organization
    c.TagActionsBy(api =>
    {
        // Check for authentication endpoints (case-insensitive)
        if (api.RelativePath?.ToLower().Contains("auth") == true)
            return new[] { "Core API" };
        if (api.RelativePath?.StartsWith("api/teacher-activity") == true)
            return new[] { "Teacher Activity API" };
        if (api.RelativePath?.StartsWith("certificate") == true)
            return new[] { "Certificate Management" };
        if (api.RelativePath?.StartsWith("leave") == true)
            return new[] { "Leave Management" };
        if (api.RelativePath?.StartsWith("discussion") == true)
            return new[] { "Discussion" };
        return new[] { "Other APIs" };
    });

    // Filter APIs by document
    c.DocInclusionPredicate((docName, apiDesc) =>
    {
        if (docName == "core-api")
        {
            return apiDesc.RelativePath?.ToLower().Contains("auth") == true;
        }
        return true; // Include all APIs in the main v1 document
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
                new string[] {}
            }
        });
    c.OperationFilter<RemoveSecurityFromOperationFilter>();
});

// Database contexts
builder.Services.AddDbContext<RtcWebApiDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

// Configure Identity with custom User and Role types
builder.Services.AddIdentity<User, Role>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;

    // SignIn settings
    options.SignIn.RequireConfirmedEmail = false; // Set to true in production
    options.SignIn.RequireConfirmedPhoneNumber = false;
})
.AddEntityFrameworkStores<RtcWebApiDbContext>()
.AddDefaultTokenProviders();

// Configure JWT Authentication
var authority = builder.Configuration["BaseUrl"] ?? "https://localhost:7181";
var signingKey = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(
        builder.Configuration["JwtOptions:Key"] ?? "ACDt1vR3lXToPQ1g3MyNACDt1vR3lXToPQ1g3MyN"));

// Register JWT Token Service
builder.Services.AddScoped<JwtTokenService>(serviceProvider =>
    new JwtTokenService(authority, signingKey, builder.Configuration));

// Register TOTP Service
builder.Services.AddScoped<ITotpService, TotpService>();

// Register Two-Factor Service
builder.Services.AddScoped<ITwoFactorService, TwoFactorService>();

// Register Auth Service
builder.Services.AddScoped<IAuthService, AuthService>();

// Configure JWT Bearer Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(jwtOptions =>
{
    jwtOptions.Authority = authority;
    jwtOptions.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = authority,
        ValidateAudience = true,
        ValidAudience = authority,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = signingKey,
        ClockSkew = TimeSpan.FromMinutes(5), // Allow 5 minutes clock skew
        RequireExpirationTime = true,
        ValidateTokenReplay = false
    };

    // Add event handlers for better debugging
    jwtOptions.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogError("JWT Authentication failed: {Error}", context.Exception.Message);
            return Task.CompletedTask;
        },
        OnMessageReceived = context =>
        {
            var authHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();

            if (authHeader != null)
            {
                // Validate the header format
                if (!authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    context.Fail("Invalid Authorization header format");
                    return Task.CompletedTask;
                }

                var token = authHeader.Substring("Bearer ".Length).Trim();
                if (string.IsNullOrEmpty(token))
                {
                    context.Fail("Empty token");
                    return Task.CompletedTask;
                }

                // Remove quotes if present (common issue with some clients)
                if (token.StartsWith("\"") && token.EndsWith("\""))
                {
                    token = token.Substring(1, token.Length - 2);
                }

                // Basic JWT format validation
                var parts = token.Split('.');
                if (parts.Length != 3)
                {
                    context.Fail("Invalid JWT token format");
                    return Task.CompletedTask;
                }

                // Set the cleaned token for further processing
                context.Token = token;
            }

            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization(options =>
{
    // Require authentication by default for all endpoints
    options.DefaultPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// Add email sender service (required for Identity API endpoints)
builder.Services.AddSingleton<IEmailSender<User>, EmailSender>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        builder => builder.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "RTC Web API - Unified System v1");
        c.SwaggerEndpoint("/swagger/core-api/swagger.json", "Core API - Authentication & User Management");
        c.RoutePrefix = "swagger";
        c.DocumentTitle = "RTC Web API - Unified System Documentation";
        c.DefaultModelsExpandDepth(0);
        c.DisplayRequestDuration();
        c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);

        // Add custom CSS to highlight authentication endpoints
        c.InjectStylesheet("/css/swagger-custom.css");
    });
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();
app.UseCors("AllowAllOrigins");

// Add Authentication and Authorization middleware
app.UseAuthentication();
app.UseAuthorization();

// Controller routing
app.MapControllers();
app.MapIdentityApi<User>();
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();