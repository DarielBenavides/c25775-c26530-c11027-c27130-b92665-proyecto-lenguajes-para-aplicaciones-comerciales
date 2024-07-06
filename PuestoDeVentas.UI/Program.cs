using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using System;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<PuestoDeVentas.BL.IAdministradorDeUsuarios, PuestoDeVentas.BL.AdministradorDeUsuarios>();
builder.Services.AddScoped<PuestoDeVentas.BL.IAdministradorDeInventarios, PuestoDeVentas.BL.AdministradorDeInventarios>();
builder.Services.AddScoped<PuestoDeVentas.BL.IAdministradorDeCajas, PuestoDeVentas.BL.AdministradorDeCajas>();
builder.Services.AddScoped<PuestoDeVentas.BL.IAdministradorDeVentas, PuestoDeVentas.BL.AdministradorDeVentas>();


builder.Services.AddControllersWithViews()
           .AddMvcOptions(options =>
           {
               options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(
                   _ => "El campo debe ser un número.");
           });

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { new CultureInfo("es-CR") };
    options.DefaultRequestCulture = new RequestCulture("es-CR");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(120);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
        .AddCookie(options =>
        {
            options.LoginPath = "/Usuarios/Login";
        }
    )
         .AddGoogle(options =>
         {
             options.REMOVED_CLIENT_ID = "963913107846-0ncsjg8vimep46tt965k4sut67622lpu.REMOVED";
             options.REMOVED_CLIENT_SECRET = "REMOVED-eBVvY4d-hcTXaHj3lN91C-QJ-css";
             options.CallbackPath = new PathString("/signin-google");
             options.Scope.Add("profile");
             options.Scope.Add("email");
         });
builder.Services.AddSession();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<PuestoDeVentas.DA.DBContexto>(x => x.UseSqlServer(connectionString));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
var supportedCultures = new[] { new CultureInfo("es-CR") };
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("es-CR"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};

app.UseRequestLocalization(localizationOptions);
app.UseSession();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Usuarios}/{action=Login}/{id?}");

app.Run();
