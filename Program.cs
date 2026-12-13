
using System;
using System.IO;
using System.Text;
using Microsoft.AspNetCore.Identity;
using ValousWorld.Web.Models.Entities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;

using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

using MySql.EntityFrameworkCore.Extensions;

using ValousWorld.Web.Data;
using ValousWorld.Web.Helpers;
using ValousWorld.Web.Services;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// DATA PROTECTION - PERSISTENT KEYS
// ============================================================

var keysDirectory = Path.Combine(
    builder.Environment.ContentRootPath,
    "DataProtection-Keys"
);

Directory.CreateDirectory(keysDirectory);

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysDirectory))
    .SetApplicationName("ValousWorld");

// ============================================================
// INTEGRATION SETTINGS
// ============================================================

builder.Services.Configure<IntegrationSettings>(
    builder.Configuration.GetSection("Integrations")
);

var integrations =
    builder.Configuration.GetSection("Integrations")
        .Get<IntegrationSettings>() ?? new IntegrationSettings();

// ============================================================
// DATABASE - MYSQL
// ============================================================

var connStr = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "DefaultConnection is missing from configuration."
    );

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(connStr)
);

// ============================================================
// JWT SETTINGS
// ============================================================

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt")
);

var jwtSettings = builder.Configuration.GetSection("Jwt")
    .Get<JwtSettings>()
    ?? throw new InvalidOperationException("JWT settings are missing.");

if (string.IsNullOrWhiteSpace(jwtSettings.Key))
    throw new InvalidOperationException("JWT signing key is missing.");

if (string.IsNullOrWhiteSpace(jwtSettings.Issuer))
    throw new InvalidOperationException("JWT issuer is missing.");

if (string.IsNullOrWhiteSpace(jwtSettings.Audience))
    throw new InvalidOperationException("JWT audience is missing.");

// ============================================================
// FORM OPTIONS
// ============================================================

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 150 * 1024 * 1024;
});

// ============================================================
// RESPONSE COMPRESSION
// ============================================================

builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

// ============================================================
// GOOGLE AUTHENTICATION CONFIGURATION
// ============================================================

var googleClientId =
    builder.Configuration["Authentication:Google:ClientId"];

var googleClientSecret =
    builder.Configuration["Authentication:Google:ClientSecret"];

if (string.IsNullOrWhiteSpace(googleClientId))
{
    throw new InvalidOperationException(
        "Google ClientId is missing from configuration."
    );
}

if (string.IsNullOrWhiteSpace(googleClientSecret))
{
    throw new InvalidOperationException(
        "Google ClientSecret is missing from configuration."
    );
}

// ============================================================
// AUTHENTICATION - MVC COOKIE + JWT + GOOGLE OAUTH
// ============================================================

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme =
        CookieAuthenticationDefaults.AuthenticationScheme;

    options.DefaultAuthenticateScheme =
        CookieAuthenticationDefaults.AuthenticationScheme;

    options.DefaultSignInScheme =
        CookieAuthenticationDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        CookieAuthenticationDefaults.AuthenticationScheme;
})

// MAIN APPLICATION COOKIE
.AddCookie(
    CookieAuthenticationDefaults.AuthenticationScheme,
    options =>
    {
        options.Cookie.Name = ".ValousWorld.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;

        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/Login";

        options.ExpireTimeSpan = TimeSpan.FromHours(1);
        options.SlidingExpiration = true;
    }
)

// TEMPORARY EXTERNAL LOGIN COOKIE
.AddCookie("ExternalTemp", options =>
{
    options.Cookie.Name = ".AspNet.External.Temp";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.Path = "/";

    options.ExpireTimeSpan = TimeSpan.FromMinutes(15);
    options.SlidingExpiration = false;
})

// JWT AUTHENTICATION
.AddJwtBearer(
    JwtBearerDefaults.AuthenticationScheme,
    options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtSettings.Key)
                )
            };
    }
)

// GOOGLE OAUTH
.AddGoogle(
    GoogleDefaults.AuthenticationScheme,
    options =>
    {
        options.ClientId = googleClientId;
        options.ClientSecret = googleClientSecret;

        options.CallbackPath = "/signin-google";

        options.SignInScheme = "ExternalTemp";
        options.SaveTokens = false;
        options.ClaimActions.MapJsonKey("valousworld@gmail.com", "valousworld@gmail.com");

        options.Scope.Add("email");
        options.Scope.Add("profile");
    }
);

// ============================================================
// AUTHORIZATION
// ============================================================

builder.Services.AddAuthorization();

// ============================================================
// APPLICATION SERVICES
// ============================================================

builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IVoucherService, VoucherService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();

builder.Services.AddScoped<IPaymentFinalizer, PaymentFinalizer>();

// ============================================================
// RAZORPAY
// ============================================================

if (integrations.Razorpay.Mode == "Live")
{
    builder.Services.AddScoped<IRazorpayService, RealRazorpayService>();
}
else
{
    builder.Services.AddScoped<IRazorpayService, MockRazorpayService>();
}

// ============================================================
// WHATSAPP
// ============================================================

if (integrations.WhatsApp.Mode == "Live")
{
    builder.Services.AddScoped<IWhatsAppService, MockWhatsAppService>();
}
else
{
    builder.Services.AddScoped<IWhatsAppService, MockWhatsAppService>();
}

// ============================================================
// DELHIVERY
// ============================================================

builder.Services.AddHttpClient<RealDelhiveryService>();

if (integrations.Delivery.IsMock)
{
    builder.Services.AddScoped<IDeliveryService, MockDeliveryService>();
}
else
{
    builder.Services.AddScoped<IDeliveryService, RealDelhiveryService>();
}

// ============================================================
// OTP SERVICE
// ============================================================

if (integrations.Otp.Mode == "Live")
{
    builder.Services.AddScoped<IOtpService, RealOtpService>();
}
else
{
    builder.Services.AddScoped<IOtpService, MockOtpService>();
}

// ============================================================
// BACKGROUND SERVICES
// ============================================================

builder.Services.AddHostedService<DelhiveryTrackingSyncService>();

builder.Services.AddHostedService<OrderExpiryBackgroundService>();

builder.Services.AddHostedService<PaymentReconciliationService>();

// ============================================================
// BUILD APPLICATION
// ============================================================

var app = builder.Build();

// ============================================================
// FORWARDED HEADERS - HOSTING / PROXY
// ============================================================
var forwardedHeadersOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto |
        ForwardedHeaders.XForwardedHost
};

forwardedHeadersOptions.KnownNetworks.Clear(); 
forwardedHeadersOptions.KnownProxies.Clear();
// Clear default trusted proxy/network restrictions only
// if your hosting provider requires this behind its proxy.
// Prefer configuring KnownProxies/KnownNetworks instead.
app.UseForwardedHeaders(forwardedHeadersOptions);

// ============================================================
// ERROR HANDLING
// ============================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ============================================================
// MIDDLEWARE PIPELINE
// ============================================================

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseResponseCompression();

app.UseAuthentication();

app.UseAuthorization();

// ============================================================
// ROUTES
// ============================================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// ============================================================
// RUN APPLICATION
// ============================================================

app.Run();
