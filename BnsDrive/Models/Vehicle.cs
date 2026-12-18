using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BnsDrive.Models;

// Araçlar tablosu
public class Vehicle
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Marka alanı zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Marka")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Model alanı zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Model")]
    public string Model { get; set; } = string.Empty;

    [Required(ErrorMessage = "Model yılı zorunludur.")]
    [Range(2000, 2030, ErrorMessage = "Model yılı 2000 ile 2030 arasında olmalıdır.")]
    [Display(Name = "Model Yılı")]
    public int Year { get; set; }

    [Required(ErrorMessage = "Plaka alanı zorunludur.")]
    [StringLength(20)]
    [Display(Name = "Plaka")]
    public string PlateNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Günlük ücret zorunludur.")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(100, 100000, ErrorMessage = "Günlük ücret 100 TL ile 100.000 TL arasında olmalıdır.")]
    [Display(Name = "Günlük Fiyat (₺)")]
    public decimal DailyPrice { get; set; }

    [Required(ErrorMessage = "Yakıt türü zorunludur.")]
    [StringLength(30)]
    [Display(Name = "Yakıt Türü")]
    public string FuelType { get; set; } = "Benzin";

    [Required(ErrorMessage = "Vites türü zorunludur.")]
    [StringLength(30)]
    [Display(Name = "Vites Türü")]
    public string Transmission { get; set; } = "Otomatik";

    [Display(Name = "Koltuk Sayısı")]
    [Range(2, 12)]
    public int SeatCount { get; set; } = 5;

    [StringLength(500)]
    [Display(Name = "Görsel Yolu")]
    public string ImageUrl { get; set; } = "/images/cars/default-car.svg";

    [StringLength(1000)]
    [Display(Name = "Araç Açıklaması")]
    public string? Description { get; set; }

    [Display(Name = "Kiralanabilir mi?")]
    public bool IsAvailable { get; set; } = true;

    // Kategori ile ilişki (Foreign Key)
    [Required(ErrorMessage = "Lütfen bir kategori seçiniz.")]
    [Display(Name = "Kategori")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    // Bir aracın birden fazla kiralama geçmişi olabilir.
    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
}
