using DB;
using DB.Models;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Services.Interface;
using Services.Servicio;
using ServiciosLocales.Identity;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("es-MX");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("es-MX");

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<BdContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("conexion")));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddErrorDescriber<SpanishIdentityErrorDescriber>()
    .AddEntityFrameworkStores<BdContext>().AddDefaultTokenProviders();
builder.Services.AddScoped<IAuth, AuthService>();
builder.Services.AddScoped<ICategory, CategoryService>();
builder.Services.AddScoped<IAccount, AccountService>();
builder.Services.AddScoped<ISocial, SocialService>();
builder.Services.AddScoped<IEmailSender, EmailService>();
builder.Services.AddScoped<IUser, UserService>();
builder.Services.AddScoped<IState, StateService>();
builder.Services.AddScoped<IMunicipalitie, MunicipalitieService>();

builder.Services.Configure<IdentityOptions>(options =>
{
    // Password settings.
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;
    // Lockout settings.
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
    options.User.RequireUniqueEmail = true;
});

builder.Services.Configure<DataProtectionTokenProviderOptions>(o =>
       o.TokenLifespan = TimeSpan.FromDays(1));

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(1);
    options.LoginPath = "/Auth/Login";
    options.AccessDeniedPath = "/Home/Denied";
    options.SlidingExpiration = true;
});

builder.Services.AddAuthentication().AddGoogle(googleOptions =>
{
    googleOptions.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    googleOptions.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
    googleOptions.Events = new OAuthEvents
    {
        OnRemoteFailure = context =>
        {
            // Redirigir a una página de error o de autenticación cancelada
            context.Response.Redirect("/iniciar-sesion?error=cancelled");
            context.HandleResponse();
            return Task.CompletedTask;
        }
    };
});
//    .AddFacebook(facebookOptions =>
//{
//    facebookOptions.AppId = builder.Configuration["Authentication:Facebook:AppId"];
//    facebookOptions.AppSecret = builder.Configuration["Authentication:Facebook:AppSecret"];
//});

var app = builder.Build();

//se crean roles por defecto
using (var scope = app.Services.CreateScope())
{
    try
    {
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        //await RolSeeder.SeedRoles(roleManager);
        //await UserSeeder.SeedUser(userManager);
    }
    catch
    {
        throw;
    }
}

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

app.UseStatusCodePagesWithReExecute("/Home/NotFound", "?statusCode={0}");

app.MapControllerRoute(
    name: "DetailProfile",
    pattern: "perfil/{username}",
    defaults: new { controller = "Account", action = "DetailProfile" }
);

app.MapControllerRoute(
    name: "FilterByCategory",
    "perfiles/categoria/{municipalitie}/{category}",
    defaults: new { controller = "Category", action = "ListProfilesByCategory" }
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();