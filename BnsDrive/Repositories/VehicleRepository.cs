using Microsoft.EntityFrameworkCore;
using BnsDrive.Data;
using BnsDrive.Models;

namespace BnsDrive.Repositories;

public class VehicleRepository : Repository<Vehicle>, IVehicleRepository
{
    public VehicleRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<Vehicle>> GetAllWithCategoryAsync()
    {
        return await _context.Vehicles
            .Include(v => v.Category)
            .OrderByDescending(v => v.Id)
            .ToListAsync();
    }

    public async Task<Vehicle?> GetByIdWithCategoryAsync(int id)
    {
        return await _context.Vehicles
            .Include(v => v.Category)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    // Kullanıcı arayüzündeki AJAX filtreleme ve Ana Sayfa tarih bazlı arama için çoklu kriter sorgusu
    public async Task<List<Vehicle>> FilterVehiclesAsync(
        int? categoryId,
        string? fuelType,
        string? transmission,
        string? searchText,
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        var query = _context.Vehicles
            .Include(v => v.Category)
            .Include(v => v.Rentals)
            .Where(v => v.IsAvailable)
            .AsQueryable();

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(v => v.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(fuelType))
        {
            query = query.Where(v => v.FuelType == fuelType);
        }

        if (!string.IsNullOrWhiteSpace(transmission))
        {
            query = query.Where(v => v.Transmission == transmission);
        }

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var term = searchText.Trim().ToLower();
            query = query.Where(v => v.Brand.ToLower().Contains(term) || v.Model.ToLower().Contains(term));
        }

        // Tarih seçildiyse o tarihlerde onaylı veya bekleyen kiralaması olmayan araçları getir
        if (startDate.HasValue && endDate.HasValue && endDate.Value > startDate.Value)
        {
            var start = startDate.Value.Date;
            var end = endDate.Value.Date;

            query = query.Where(v => !v.Rentals.Any(r =>
                (r.Status == RentalStatus.Approved || r.Status == RentalStatus.Pending) &&
                start <= r.EndDate &&
                end >= r.StartDate));
        }

        return await query.OrderBy(v => v.DailyPrice).ToListAsync();
    }
}
