using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BnsDrive.Models;

namespace BnsDrive.Data;

// Uygulama ilk kez çalıştığında veritabanında temel roller, admin hesabı,
// örnek kategoriler, araçlar ve yorumlar yoksa otomatik olarak oluşturan başlangıç sınıfı.
public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();

        await context.Database.MigrateAsync();

        // 1. Rolleri oluştur (Admin ve Member)
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new AppRole
            {
                Name = "Admin",
                Description = "Sistem yöneticisi; araç, kiralama ve rol yönetimi yetkisine sahiptir."
            });
        }

        if (!await roleManager.RoleExistsAsync("Member"))
        {
            await roleManager.CreateAsync(new AppRole
            {
                Name = "Member",
                Description = "Standart üye; araç kiralama ve kendi taleplerini yönetme yetkisine sahiptir."
            });
        }

        // 2. Varsayılan Admin kullanıcısını oluştur
        var adminEmail = "admin@bnsdrive.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Sistem Yöneticisi",
                PhoneNumber = "05550000001",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // 3. Örnek Müşteri (Member) kullanıcısını oluştur
        var memberEmail = "uye@bnsdrive.com";
        var memberUser = await userManager.FindByEmailAsync(memberEmail);
        if (memberUser == null)
        {
            memberUser = new AppUser
            {
                UserName = memberEmail,
                Email = memberEmail,
                FullName = "Ahmet Yılmaz",
                PhoneNumber = "05551112233",
                DriverLicenseNumber = "B-123456",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(memberUser, "Uye123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(memberUser, "Member");
            }
        }

        // 4. Kategorileri ekle
        if (!await context.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new Category { Name = "Sedan", Description = "Konforlu ve şık şehir içi / uzun yol binek araçları" },
                new Category { Name = "SUV", Description = "Geniş iç hacimli, yüksek sürüş pozisyonlu arazi ve aile araçları" },
                new Category { Name = "Hatchback", Description = "Ekonomik, pratik ve park etmesi kolay kompakt araçlar" },
                new Category { Name = "Elektrikli", Description = "Sıfır emisyonlu, sessiz ve yeni nesil elektrikli araçlar" }
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }

        // 5. Örnek Araçları (gerçekçi görsellerle) ekle
        if (!await context.Vehicles.AnyAsync())
        {
            var sedanId = await context.Categories.Where(c => c.Name == "Sedan").Select(c => c.Id).FirstAsync();
            var suvId = await context.Categories.Where(c => c.Name == "SUV").Select(c => c.Id).FirstAsync();
            var hatchId = await context.Categories.Where(c => c.Name == "Hatchback").Select(c => c.Id).FirstAsync();
            var electricId = await context.Categories.Where(c => c.Name == "Elektrikli").Select(c => c.Id).FirstAsync();

            var vehicles = new List<Vehicle>
            {
                new Vehicle
                {
                    Brand = "BMW",
                    Model = "320i M Sport",
                    Year = 2024,
                    PlateNumber = "07 BNS 101",
                    DailyPrice = 3450,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    SeatCount = 5,
                    CategoryId = sedanId,
                    ImageUrl = "https://images.unsplash.com/photo-1555215695-3004980ad54e?auto=format&fit=crop&w=900&q=80",
                    Description = "Sportif sürüş dinamikleri, M Sport paket ve üst düzey sürüş konforu.",
                    IsAvailable = true
                },
                new Vehicle
                {
                    Brand = "Mercedes-Benz",
                    Model = "C200 AMG",
                    Year = 2024,
                    PlateNumber = "07 BNS 202",
                    DailyPrice = 3800,
                    FuelType = "Hibrit",
                    Transmission = "Otomatik",
                    SeatCount = 5,
                    CategoryId = sedanId,
                    ImageUrl = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?auto=format&fit=crop&w=900&q=80",
                    Description = "Dijital kokpit, ambiyans aydınlatma ve sessiz hibrit performans.",
                    IsAvailable = true
                },
                new Vehicle
                {
                    Brand = "Range Rover",
                    Model = "Evoque",
                    Year = 2024,
                    PlateNumber = "07 BNS 303",
                    DailyPrice = 4200,
                    FuelType = "Dizel",
                    Transmission = "Otomatik",
                    SeatCount = 5,
                    CategoryId = suvId,
                    ImageUrl = "https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?auto=format&fit=crop&w=900&q=80",
                    Description = "Panoramik cam tavan, dört çeker sürüş ve prestijli SUV tasarımı.",
                    IsAvailable = true
                },
                new Vehicle
                {
                    Brand = "Volkswagen",
                    Model = "Tiguan R-Line",
                    Year = 2023,
                    PlateNumber = "07 BNS 404",
                    DailyPrice = 2450,
                    FuelType = "Dizel",
                    Transmission = "Otomatik",
                    SeatCount = 5,
                    CategoryId = suvId,
                    ImageUrl = "https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?auto=format&fit=crop&w=900&q=80",
                    Description = "Geniş bagaj hacmi ve aile yolculukları için ideal güvenlik donanımları.",
                    IsAvailable = true
                },
                new Vehicle
                {
                    Brand = "Volkswagen",
                    Model = "Golf GTI",
                    Year = 2024,
                    PlateNumber = "07 BNS 505",
                    DailyPrice = 1950,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    SeatCount = 5,
                    CategoryId = hatchId,
                    ImageUrl = "https://images.unsplash.com/photo-1541899481282-d53bffe3c35d?auto=format&fit=crop&w=900&q=80",
                    Description = "Dinamik sürüş, kompakt boyutlar ve şehir içi pratiklik.",
                    IsAvailable = true
                },
                new Vehicle
                {
                    Brand = "Tesla",
                    Model = "Model Y Long Range",
                    Year = 2025,
                    PlateNumber = "07 BNS 606",
                    DailyPrice = 3200,
                    FuelType = "Elektrik",
                    Transmission = "Otomatik",
                    SeatCount = 5,
                    CategoryId = electricId,
                    ImageUrl = "https://images.unsplash.com/photo-1560958089-b8a1929cea89?auto=format&fit=crop&w=900&q=80",
                    Description = "533 km menzil, otopilot desteği ve sıfır emisyonlu sessiz sürüş.",
                    IsAvailable = true
                }
            };

            await context.Vehicles.AddRangeAsync(vehicles);
            await context.SaveChangesAsync();

            // 6. Örnek Müşteri Yorumları ekle
            if (memberUser != null)
            {
                var firstCar = vehicles.First();
                var electricCar = vehicles.Last();

                await context.Reviews.AddRangeAsync(
                    new Review
                    {
                        VehicleId = firstCar.Id,
                        AppUserId = memberUser.Id,
                        Rating = 5,
                        Comment = "Araç tertemiz ve bakımlıydı, teslim alma süreci çok hızlı ilerledi. Kesinlikle tavsiye ederim.",
                        CreatedAt = DateTime.Now.AddDays(-3)
                    },
                    new Review
                    {
                        VehicleId = electricCar.Id,
                        AppUserId = memberUser.Id,
                        Rating = 5,
                        Comment = "Elektrikli sürüş deneyimi harikaydı. Uzun yolda hiç yormadı.",
                        CreatedAt = DateTime.Now.AddDays(-1)
                    }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
