using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BnsDrive.Models;
using BnsDrive.Repositories;
using BnsDrive.ViewModels;

namespace BnsDrive.Controllers;

public class HomeController : Controller
{
    private readonly IVehicleRepository _vehicleRepo;
    private readonly IRepository<Category> _categoryRepo;

    public HomeController(IVehicleRepository vehicleRepo, IRepository<Category> categoryRepo)
    {
        _vehicleRepo = vehicleRepo;
        _categoryRepo = categoryRepo;
    }

    // Ana sayfa: Öne çıkan müsait araçları ve kategorileri getirir
    public async Task<IActionResult> Index()
    {
        var allVehicles = await _vehicleRepo.GetAllWithCategoryAsync();
        var featuredVehicles = allVehicles
            .Where(v => v.IsAvailable)
            .Take(6)
            .ToList();

        ViewBag.Categories = await _categoryRepo.GetAllAsync();
        return View(featuredVehicles);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
