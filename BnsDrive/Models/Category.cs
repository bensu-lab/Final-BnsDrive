using System.ComponentModel.DataAnnotations;

namespace BnsDrive.Models;

// Araç kategorileri tablosu (Örn: SUV, Sedan, Hatchback, Elektrikli)
public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Kategori adı en fazla 50 karakter olabilir.")]
    [Display(Name = "Kategori Adı")]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    // Bir kategoride birden fazla araç bulunabilir (1-N ilişki).
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
