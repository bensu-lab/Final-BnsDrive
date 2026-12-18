using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BnsDrive.Models;
using BnsDrive.Repositories;
using BnsDrive.ViewModels;

namespace BnsDrive.Controllers;

// Yönetici Paneli Controller'ı. Sadece "Admin" rolündeki kullanıcılar erişebilir.
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IVehicleRepository _vehicleRepo;
    private readonly IRentalRepository _rentalRepo;
    private readonly IRepository<Category> _categoryRepo;
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<AppRole> _roleManager;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _env;

    public AdminController(
        IVehicleRepository vehicleRepo,
        IRentalRepository rentalRepo,
        IRepository<Category> categoryRepo,
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager,
        IMapper mapper,
        IWebHostEnvironment env)
    {
        _vehicleRepo = vehicleRepo;
        _rentalRepo = rentalRepo;
        _categoryRepo = categoryRepo;
        _userManager = userManager;
        _roleManager = roleManager;
        _mapper = mapper;
        _env = env;
    }

    // 1. Yönetici Dashboard (İstatistikler + Chart.js Verileri)
    public async Task<IActionResult> Index()
    {
        var vehicles = await _vehicleRepo.GetAllWithCategoryAsync();
        var rentals = await _rentalRepo.GetAllWithDetailsAsync();
        var categories = await _categoryRepo.GetAllAsync();
        var usersCount = await _userManager.Users.CountAsync();

        var model = new AdminDashboardViewModel
        {
            TotalVehicles = vehicles.Count,
            AvailableVehicles = vehicles.Count(v => v.IsAvailable),
            PendingRentalsCount = rentals.Count(r => r.Status == RentalStatus.Pending),
            ApprovedRentalsCount = rentals.Count(r => r.Status == RentalStatus.Approved),
            TotalUsersCount = usersCount,
            TotalApprovedRevenue = rentals
                .Where(r => r.Status == RentalStatus.Approved)
                .Sum(r => r.TotalPrice),
            RecentRentals = rentals.Take(8).ToList(),

            // Chart.js Grafik 1: Kategoriye göre araç sayıları
            CategoryLabels = categories.Select(c => c.Name).ToList(),
            CategoryVehicleCounts = categories.Select(c => vehicles.Count(v => v.CategoryId == c.Id)).ToList(),

            // Chart.js Grafik 2: Kiralama durum dağılımı
            RentalStatusLabels = new List<string> { "Beklemede", "Onaylandı", "Reddedildi", "İptal Edildi" },
            RentalStatusCounts = new List<int>
            {
                rentals.Count(r => r.Status == RentalStatus.Pending),
                rentals.Count(r => r.Status == RentalStatus.Approved),
                rentals.Count(r => r.Status == RentalStatus.Rejected),
                rentals.Count(r => r.Status == RentalStatus.Cancelled)
            }
        };

        return View(model);
    }

    // 2. Araç Yönetimi (Listeleme)
    public async Task<IActionResult> Vehicles()
    {
        var vehicles = await _vehicleRepo.GetAllWithCategoryAsync();
        return View(vehicles);
    }

    // Araç Ekleme (GET)
    [HttpGet]
    public async Task<IActionResult> CreateVehicle()
    {
        var model = new VehicleFormViewModel
        {
            Categories = await GetCategorySelectListAsync()
        };
        return View(model);
    }

    // Araç Ekleme (POST) - AutoMapper ve Dosya Yükleme (IFormFile) destekli
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateVehicle(VehicleFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Categories = await GetCategorySelectListAsync();
            return View(vm);
        }

        // Aynı plaka daha önce eklenmiş mi kontrol et
        var normalizedPlate = vm.PlateNumber.Trim().ToUpper();
        var plateExists = (await _vehicleRepo.FindAsync(v => v.PlateNumber == normalizedPlate)).Any();
        if (plateExists)
        {
            ModelState.AddModelError("PlateNumber", "Bu plaka numarası sistemde zaten kayıtlıdır.");
            vm.Categories = await GetCategorySelectListAsync();
            return View(vm);
        }

        // AutoMapper ile ViewModel'den Vehicle Entity'sine dönüştür
        var vehicle = _mapper.Map<Vehicle>(vm);
        vehicle.PlateNumber = normalizedPlate;

        // Bilgisayardan dosya seçildiyse wwwroot/uploads/vehicles klasörüne kaydet
        if (vm.ImageFile != null && vm.ImageFile.Length > 0)
        {
            vehicle.ImageUrl = await SaveVehicleImageAsync(vm.ImageFile);
        }
        else if (string.IsNullOrWhiteSpace(vm.ImageUrl))
        {
            vehicle.ImageUrl = "/images/cars/car-sedan.svg";
        }

        await _vehicleRepo.AddAsync(vehicle);
        TempData["SuccessMessage"] = $"{vehicle.Brand} {vehicle.Model} başarıyla eklendi.";
        return RedirectToAction(nameof(Vehicles));
    }

    // Araç Düzenleme (GET)
    [HttpGet]
    public async Task<IActionResult> EditVehicle(int id)
    {
        var vehicle = await _vehicleRepo.GetByIdAsync(id);
        if (vehicle == null)
        {
            return NotFound();
        }

        // AutoMapper ile Entity'den ViewModel'e dönüştür
        var model = _mapper.Map<VehicleFormViewModel>(vehicle);
        model.Categories = await GetCategorySelectListAsync();

        return View(model);
    }

    // Araç Düzenleme (POST) - AutoMapper ve Dosya Yükleme destekli
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditVehicle(VehicleFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Categories = await GetCategorySelectListAsync();
            return View(vm);
        }

        var vehicle = await _vehicleRepo.GetByIdAsync(vm.Id);
        if (vehicle == null)
        {
            return NotFound();
        }

        var normalizedPlate = vm.PlateNumber.Trim().ToUpper();
        var plateConflict = (await _vehicleRepo.FindAsync(v => v.PlateNumber == normalizedPlate && v.Id != vm.Id)).Any();
        if (plateConflict)
        {
            ModelState.AddModelError("PlateNumber", "Bu plaka başka bir araçta kayıtlıdır.");
            vm.Categories = await GetCategorySelectListAsync();
            return View(vm);
        }

        var oldImageUrl = vehicle.ImageUrl;

        // AutoMapper ile mevcut Entity üzerine yeni form alanlarını aktar
        _mapper.Map(vm, vehicle);
        vehicle.PlateNumber = normalizedPlate;

        if (vm.ImageFile != null && vm.ImageFile.Length > 0)
        {
            vehicle.ImageUrl = await SaveVehicleImageAsync(vm.ImageFile);
        }
        else if (string.IsNullOrWhiteSpace(vm.ImageUrl))
        {
            vehicle.ImageUrl = oldImageUrl;
        }

        await _vehicleRepo.UpdateAsync(vehicle);
        TempData["SuccessMessage"] = $"{vehicle.Brand} {vehicle.Model} bilgileri güncellendi.";
        return RedirectToAction(nameof(Vehicles));
    }

    // AJAX ile Araç Silme
    [HttpPost]
    public async Task<IActionResult> DeleteVehicle(int id)
    {
        var vehicle = await _vehicleRepo.GetByIdAsync(id);
        if (vehicle == null)
        {
            return Json(new { success = false, message = "Araç bulunamadı." });
        }

        var hasRentals = (await _rentalRepo.FindAsync(r => r.VehicleId == id)).Any();
        if (hasRentals)
        {
            return Json(new { success = false, message = "Bu araca ait kiralama geçmişi olduğu için silinemez. Düzenle sayfasından pasif duruma alabilirsiniz." });
        }

        await _vehicleRepo.DeleteAsync(vehicle);
        return Json(new { success = true, message = "Araç başarıyla silindi." });
    }

    // 3. Kategori Yönetimi
    public async Task<IActionResult> Categories()
    {
        var categories = await _categoryRepo.GetAllAsync();
        return View(categories);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["ErrorMessage"] = "Kategori adı boş bırakılamaz.";
            return RedirectToAction(nameof(Categories));
        }

        await _categoryRepo.AddAsync(new Category
        {
            Name = name.Trim(),
            Description = description?.Trim()
        });

        TempData["SuccessMessage"] = "Kategori eklendi.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _categoryRepo.GetByIdAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        var hasVehicles = (await _vehicleRepo.FindAsync(v => v.CategoryId == id)).Any();
        if (hasVehicles)
        {
            TempData["ErrorMessage"] = "Bu kategoriye bağlı araçlar bulunduğu için silinemez.";
            return RedirectToAction(nameof(Categories));
        }

        await _categoryRepo.DeleteAsync(category);
        TempData["SuccessMessage"] = "Kategori silindi.";
        return RedirectToAction(nameof(Categories));
    }

    // 4. Kiralama Talepleri Yönetimi
    public async Task<IActionResult> Rentals()
    {
        var rentals = await _rentalRepo.GetAllWithDetailsAsync();
        return View(rentals);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateRentalStatus(int id, RentalStatus status)
    {
        var rental = await _rentalRepo.GetByIdAsync(id);
        if (rental == null)
        {
            return Json(new { success = false, message = "Kiralama kaydı bulunamadı." });
        }

        rental.Status = status;
        await _rentalRepo.UpdateAsync(rental);

        var statusText = status switch
        {
            RentalStatus.Approved => "Onaylandı",
            RentalStatus.Rejected => "Reddedildi",
            RentalStatus.Cancelled => "İptal Edildi",
            _ => "Beklemede"
        };

        return Json(new { success = true, statusText, statusCode = (int)status });
    }

    // 5. Kullanıcı ve Rol Yönetimi
    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users.ToListAsync();
        var allRoles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
        var model = new List<UserRoleViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            model.Add(new UserRoleViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber,
                AssignedRoles = roles.ToList(),
                AllRoles = allRoles
            });
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleRole(string userId, string roleName)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || !await _roleManager.RoleExistsAsync(roleName))
        {
            TempData["ErrorMessage"] = "Kullanıcı veya rol bulunamadı.";
            return RedirectToAction(nameof(Users));
        }

        var currentUserId = _userManager.GetUserId(User);
        if (user.Id == currentUserId && roleName == "Admin")
        {
            TempData["ErrorMessage"] = "Kendi Admin yetkinizi kaldıramazsınız.";
            return RedirectToAction(nameof(Users));
        }

        if (await _userManager.IsInRoleAsync(user, roleName))
        {
            await _userManager.RemoveFromRoleAsync(user, roleName);
            TempData["SuccessMessage"] = $"{user.FullName} kullanıcısından '{roleName}' rolü kaldırıldı.";
        }
        else
        {
            await _userManager.AddToRoleAsync(user, roleName);
            TempData["SuccessMessage"] = $"{user.FullName} kullanıcısına '{roleName}' rolü verildi.";
        }

        return RedirectToAction(nameof(Users));
    }

    private async Task<List<SelectListItem>> GetCategorySelectListAsync()
    {
        var categories = await _categoryRepo.GetAllAsync();
        return categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        }).ToList();
    }

    // Yüklenen araç fotoğrafını wwwroot/uploads/vehicles içine kaydeden yardımcı metot
    private async Task<string> SaveVehicleImageAsync(IFormFile file)
    {
        var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "vehicles");
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        var uniqueFileName = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName);
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return "/uploads/vehicles/" + uniqueFileName;
    }
}
