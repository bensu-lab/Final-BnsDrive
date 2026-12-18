using Microsoft.EntityFrameworkCore;
using BnsDrive.Data;
using BnsDrive.Models;

namespace BnsDrive.Repositories;

public class RentalRepository : Repository<Rental>, IRentalRepository
{
    public RentalRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<Rental>> GetAllWithDetailsAsync()
    {
        return await _context.Rentals
            .Include(r => r.Vehicle)
            .ThenInclude(v => v!.Category)
            .Include(r => r.AppUser)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Rental>> GetByUserIdAsync(string userId)
    {
        return await _context.Rentals
            .Include(r => r.Vehicle)
            .ThenInclude(v => v!.Category)
            .Where(r => r.AppUserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<Rental?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.Rentals
            .Include(r => r.Vehicle)
            .Include(r => r.AppUser)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    // Seçilen aracın, istenen tarih aralığında onaylanmış veya bekleyen başka bir kiralaması var mı?
    public async Task<bool> HasDateConflictAsync(int vehicleId, DateTime startDate, DateTime endDate)
    {
        return await _context.Rentals.AnyAsync(r =>
            r.VehicleId == vehicleId &&
            (r.Status == RentalStatus.Approved || r.Status == RentalStatus.Pending) &&
            startDate <= r.EndDate &&
            endDate >= r.StartDate);
    }
}
