using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BnsDrive.Data;
using BnsDrive.Models;
using BnsDrive.Repositories;
using BnsDrive.ViewModels;

namespace BnsDrive.Controllers;

public class VehiclesController : Controller
{
    private readonly IVehicleRepository _vehicleRepo;
    private readonly IRepository<Category> _categoryRepo;
    private readonly IRepository<Review> _reviewRepo;
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public VehiclesController(
        IVehicleRepository vehicleRepo,
        IRepository<Category> categoryRepo,
        IRepository<Review> reviewRepo,
        AppDbContext context,
        UserManager<AppUser> userManager)
    {
        _vehicleRepo = vehicleRepo;
        _categoryRepo = categoryRepo;
        _reviewRepo = reviewRepo;
        _context = context;
        _userManager = userManager;
    }

    // Araçlar listeleme sayfası (Ana sayfadan gelen tarih ve kategori parametrelerini destekler)
    public async Task<IActionResult> Index(int? categoryId, DateTime? startDate, DateTime? endDate)
    {
        ViewBag.Categories = await _categoryRepo.GetAllAsync();
        ViewBag.SelectedCategoryId = categoryId;
        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

        var vehicles = await _vehicleRepo.FilterVehiclesAsync(categoryId, null, null, null, startDate, endDate);
        return View(vehicles);
    }

    // AJAX ile sayfa yenilenmeden araç filtreleme endpoint'i
    [HttpGet]
    public async Task<IActionResult> FilterVehicles(
        int? categoryId,
        string? fuelType,
        string? transmission,
        string? searchText,
        DateTime? startDate,
        DateTime? endDate)
    {
        var filtered = await _vehicleRepo.FilterVehiclesAsync(categoryId, fuelType, transmission, searchText, startDate, endDate);
        return PartialView("_VehicleListPartial", filtered);
    }

    // Araç detay sayfası ve müşteri yorumları
    public async Task<IActionResult> Details(int id)
    {
        var vehicle = await _vehicleRepo.GetByIdWithCategoryAsync(id);
        if (vehicle == null)
        {
            return NotFound();
        }

        var reviews = await _context.Reviews
            .Include(r => r.AppUser)
            .Where(r => r.VehicleId == id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var avgRating = reviews.Any() ? Math.Round(reviews.Average(r => r.Rating), 1) : 0;

        var viewModel = new VehicleDetailsViewModel
        {
            Vehicle = vehicle,
            Reviews = reviews,
            AverageRating = avgRating
        };

        return View(viewModel);
    }

    // Giriş yapmış kullanıcının araca yorum ve puan eklemesi
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int vehicleId, int newRating, string newComment)
    {
        if (string.IsNullOrWhiteSpace(newComment) || newRating < 1 || newRating > 5)
        {
            TempData["ErrorMessage"] = "Lütfen geçerli bir puan (1-5) ve yorum yazınız.";
            return RedirectToAction(nameof(Details), new { id = vehicleId });
        }

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var review = new Review
        {
            VehicleId = vehicleId,
            AppUserId = userId,
            Rating = newRating,
            Comment = newComment.Trim(),
            CreatedAt = DateTime.Now
        };

        await _reviewRepo.AddAsync(review);
        TempData["SuccessMessage"] = "Değerlendirmeniz eklendi. Teşekkür ederiz!";
        return RedirectToAction(nameof(Details), new { id = vehicleId });
    }
}
