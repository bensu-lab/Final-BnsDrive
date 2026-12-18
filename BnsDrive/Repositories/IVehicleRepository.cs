using BnsDrive.Models;

namespace BnsDrive.Repositories;

// Araçlara özel veritabanı sorguları için arayüz (IRepository<Vehicle> yeteneklerini miras alır).
public interface IVehicleRepository : IRepository<Vehicle>
{
    Task<List<Vehicle>> GetAllWithCategoryAsync();
    Task<Vehicle?> GetByIdWithCategoryAsync(int id);
    Task<List<Vehicle>> FilterVehiclesAsync(
        int? categoryId,
        string? fuelType,
        string? transmission,
        string? searchText,
        DateTime? startDate = null,
        DateTime? endDate = null);
}
