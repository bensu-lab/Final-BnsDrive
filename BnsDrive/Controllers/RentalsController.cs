using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using BnsDrive.Hubs;
using BnsDrive.Models;
using BnsDrive.Repositories;
using BnsDrive.ViewModels;

namespace BnsDrive.Controllers;

// Sadece giriş yapmış kullanıcılar araç kiralayabilir ve kiralamalarını görebilir.
[Authorize]
public class RentalsController : Controller
{
    private readonly IRentalRepository _rentalRepo;
    private readonly IVehicleRepository _vehicleRepo;
    private readonly UserManager<AppUser> _userManager;
    private readonly IHubContext<RentalHub> _hubContext;

    public RentalsController(
        IRentalRepository rentalRepo,
        IVehicleRepository vehicleRepo,
        UserManager<AppUser> userManager,
        IHubContext<RentalHub> hubContext)
    {
        _rentalRepo = rentalRepo;
        _vehicleRepo = vehicleRepo;
        _userManager = userManager;
        _hubContext = hubContext;
    }

    // Giriş yapan kullanıcının kendi kiralama talepleri
    public async Task<IActionResult> MyRentals()
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var rentals = await _rentalRepo.GetByUserIdAsync(userId);
        return View(rentals);
    }

    // Kiralama talep formu (GET)
    [HttpGet]
    public async Task<IActionResult> Create(int vehicleId)
    {
        var vehicle = await _vehicleRepo.GetByIdWithCategoryAsync(vehicleId);
        if (vehicle == null || !vehicle.IsAvailable)
        {
            TempData["ErrorMessage"] = "Seçilen araç şu anda kiralamaya uygun değildir.";
            return RedirectToAction("Index", "Vehicles");
        }

        var model = new RentalCreateViewModel
        {
            VehicleId = vehicle.Id,
            Vehicle = vehicle,
            StartDate = DateTime.Today.AddDays(1),
            EndDate = DateTime.Today.AddDays(3)
        };

        return View(model);
    }

    // Kiralama talebini kaydet ve Admin paneline SignalR ile anlık bildirim gönder (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RentalCreateViewModel model)
    {
        var vehicle = await _vehicleRepo.GetByIdWithCategoryAsync(model.VehicleId);
        if (vehicle == null || !vehicle.IsAvailable)
        {
            return NotFound();
        }

        model.Vehicle = vehicle;

        if (model.StartDate < DateTime.Today)
        {
            ModelState.AddModelError("StartDate", "Alış tarihi bugünden eski olamaz.");
        }

        if (model.EndDate <= model.StartDate)
        {
            ModelState.AddModelError("EndDate", "Teslim tarihi, alış tarihinden en az 1 gün sonra olmalıdır.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Tarih çakışması kontrolü
        var hasConflict = await _rentalRepo.HasDateConflictAsync(vehicle.Id, model.StartDate, model.EndDate);
        if (hasConflict)
        {
            ModelState.AddModelError(string.Empty, "Seçtiğiniz tarihler arasında bu araç için zaten bir kiralama talebi veya onaylı rezervasyon bulunmaktadır.");
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        var totalDays = (model.EndDate.Date - model.StartDate.Date).Days;
        var totalPrice = totalDays * vehicle.DailyPrice;
        // 7 gün ve üzeri kiralamalarda %15 uzun süreli kiralama indirimi uygula
        if (totalDays >= 7)
        {
            totalPrice = Math.Round(totalPrice * 0.85m, 2);
        }

        var rental = new Rental
        {
            AppUserId = user.Id,
            VehicleId = vehicle.Id,
            StartDate = model.StartDate.Date,
            EndDate = model.EndDate.Date,
            TotalPrice = totalPrice,
            Status = RentalStatus.Pending,
            Notes = model.Notes,
            CreatedAt = DateTime.Now
        };

        await _rentalRepo.AddAsync(rental);

        // SignalR ile Admin panelindeki yöneticilere anlık bildirim gönder
        await _hubContext.Clients.Group("Admins").SendAsync("ReceiveRentalNotification", new
        {
            rentalId = rental.Id,
            customerName = user.FullName,
            vehicleName = $"{vehicle.Brand} {vehicle.Model}",
            dateRange = $"{rental.StartDate:dd.MM.yyyy} - {rental.EndDate:dd.MM.yyyy}",
            totalPrice = totalPrice.ToString("N0") + " ₺",
            createdAt = DateTime.Now.ToString("HH:mm")
        });

        TempData["SuccessMessage"] = "Kiralama talebiniz alındı! Yönetici onayından sonra durumunuz güncellenecektir.";
        return RedirectToAction(nameof(MyRentals));
    }

    // Kullanıcının bekleyen talebini iptal etmesi
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = _userManager.GetUserId(User);
        var rental = await _rentalRepo.GetByIdAsync(id);

        if (rental == null || rental.AppUserId != userId)
        {
            return NotFound();
        }

        if (rental.Status == RentalStatus.Pending)
        {
            rental.Status = RentalStatus.Cancelled;
            await _rentalRepo.UpdateAsync(rental);
            TempData["SuccessMessage"] = "Kiralama talebiniz iptal edildi.";
        }

        return RedirectToAction(nameof(MyRentals));
    }
}
