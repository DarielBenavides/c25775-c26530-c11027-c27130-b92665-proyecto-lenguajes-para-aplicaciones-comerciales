using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<PuestoDeVentas.BL.IAdministradorDeUsuarios, PuestoDeVentas.BL.AdministradorDeUsuarios>();
builder.Services.AddScoped<PuestoDeVentas.BL.IAdministradorDeInventarios, PuestoDeVentas.BL.AdministradorDeInventarios>();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<PuestoDeVentas.DA.DBContexto>(x => x.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<PuestoDeVentas.DA.DBContexto>();

builder.Services.AddAuthentication()
   .AddGoogle(options =>
   {
       IConfigurationSection googleAuthNSection =
       config.GetSection("Authentication:Google");
       options.REMOVED_CLIENT_ID = googleAuthNSection["REMOVED_CLIENT_ID"];
       options.REMOVED_CLIENT_SECRET = googleAuthNSection["REMOVED_CLIENT_SECRET"];
   })
   .AddFacebook(options =>
   {
       IConfigurationSection FBAuthNSection =
       config.GetSection("Authentication:FB");
       options.REMOVED_CLIENT_ID = FBAuthNSection["REMOVED_CLIENT_ID"];
       options.REMOVED_CLIENT_SECRET = FBAuthNSection["REMOVED_CLIENT_SECRET"];
   })

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Usuarios}/{action=Login}/{id?}");

app.Run();
