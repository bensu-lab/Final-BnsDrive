using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BnsDrive.Models;

// IdentityUser sınıfından kalıtım alarak standart üyelik alanlarına
// kendi projemize özel Ad Soyad, Ehliyet No ve Kayıt Tarihi alanlarını ekliyoruz.
public class AppUser : IdentityUser
{
    [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(30)]
    [Display(Name = "Ehliyet Numarası")]
    public string? DriverLicenseNumber { get; set; }

    [Display(Name = "Kayıt Tarihi")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Bir kullanıcının birden fazla kiralama talebi olabilir (1-N ilişki).
    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
}
