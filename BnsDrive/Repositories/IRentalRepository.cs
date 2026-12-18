using BnsDrive.Models;

namespace BnsDrive.Repositories;

// Kiralama işlemlerine özel sorgular için arayüz.
public interface IRentalRepository : IRepository<Rental>
{
    Task<List<Rental>> GetAllWithDetailsAsync();
    Task<List<Rental>> GetByUserIdAsync(string userId);
    Task<Rental?> GetByIdWithDetailsAsync(int id);
    Task<bool> HasDateConflictAsync(int vehicleId, DateTime startDate, DateTime endDate);
}
