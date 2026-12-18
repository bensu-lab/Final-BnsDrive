using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BnsDrive.Data;
using BnsDrive.Hubs;
using BnsDrive.Mapping;
using BnsDrive.Models;
using BnsDrive.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1. MVC desteği
builder.Services.AddControllersWithViews();

// 2. SQL Server ve Entity Framework Core (Code-First) bağlantısı
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. ASP.NET Identity üyelik ve rol sistemi kurulumu
builder.Services.AddIdentity<AppUser, AppRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// 4. Cookie bazlı oturum açma ve yetkilendirme ayarları
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.Name = "BnsDrive.Auth";
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
});

// 5. Repository Deseni (Dependency Injection kayıtları)
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<IRentalRepository, RentalRepository>();

// 6. AutoMapper kaydı
builder.Services.AddAutoMapper(typeof(MappingProfile));

// 7. SignalR gerçek zamanlı bildirim servisi
builder.Services.AddSignalR();

var app = builder.Build();

// Uygulama açılışında veritabanı migration ve başlangıç verilerini (Seed) çalıştır
await DbInitializer.SeedAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<RentalHub>("/rentalHub");

app.Run();
