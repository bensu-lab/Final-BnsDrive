using BnsDrive.Models;

namespace BnsDrive.ViewModels;

// Yönetici Paneli ana sayfasındaki istatistikler, Chart.js grafikleri ve son talepler için ViewModel
public class AdminDashboardViewModel
{
    public int TotalVehicles { get; set; }
    public int AvailableVehicles { get; set; }
    public int PendingRentalsCount { get; set; }
    public int ApprovedRentalsCount { get; set; }
    public int TotalUsersCount { get; set; }
    public decimal TotalApprovedRevenue { get; set; }
    public List<Rental> RecentRentals { get; set; } = new();

    // Chart.js grafikleri için veriler
    public List<string> CategoryLabels { get; set; } = new();
    public List<int> CategoryVehicleCounts { get; set; } = new();
    public List<string> RentalStatusLabels { get; set; } = new();
    public List<int> RentalStatusCounts { get; set; } = new();
}

// Kullanıcı ve rol yönetimi sayfası için ViewModel
public class UserRoleViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public List<string> AssignedRoles { get; set; } = new();
    public List<string> AllRoles { get; set; } = new();
}

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
