using Microsoft.AspNetCore.Identity;

namespace BnsDrive.Models;

// Sistemdeki rolleri (Admin, Member) yönetmek için IdentityRole sınıfından kalıtım alıyoruz.
public class AppRole : IdentityRole
{
    public string? Description { get; set; }
}
