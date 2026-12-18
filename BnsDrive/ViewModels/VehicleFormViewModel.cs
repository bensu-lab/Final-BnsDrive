using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BnsDrive.ViewModels;

// Admin panelinde araç ekleme ve güncelleme formları için ViewModel
public class VehicleFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Marka zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Marka")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Model zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Model")]
    public string Model { get; set; } = string.Empty;

    [Required(ErrorMessage = "Model yılı zorunludur.")]
    [Range(2000, 2030, ErrorMessage = "Model yılı 2000 ile 2030 arasında olmalıdır.")]
    [Display(Name = "Model Yılı")]
    public int Year { get; set; } = DateTime.Now.Year;

    [Required(ErrorMessage = "Plaka zorunludur.")]
    [StringLength(20)]
    [Display(Name = "Plaka")]
    public string PlateNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Günlük fiyat zorunludur.")]
    [Range(100, 100000, ErrorMessage = "Günlük fiyat 100 TL ile 100.000 TL arasında olmalıdır.")]
    [Display(Name = "Günlük Fiyat (₺)")]
    public decimal DailyPrice { get; set; }

    [Required(ErrorMessage = "Yakıt türü zorunludur.")]
    [Display(Name = "Yakıt Türü")]
    public string FuelType { get; set; } = "Benzin";

    [Required(ErrorMessage = "Vites türü zorunludur.")]
    [Display(Name = "Vites Türü")]
    public string Transmission { get; set; } = "Otomatik";

    [Range(2, 12, ErrorMessage = "Koltuk sayısı 2 ile 12 arasında olmalıdır.")]
    [Display(Name = "Koltuk Sayısı")]
    public int SeatCount { get; set; } = 5;

    [Display(Name = "Görsel URL (Opsiyonel)")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Bilgisayardan Fotoğraf Yükle")]
    public IFormFile? ImageFile { get; set; }

    [StringLength(1000)]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [Display(Name = "Kiralanabilir (Aktif)")]
    public bool IsAvailable { get; set; } = true;

    [Required(ErrorMessage = "Lütfen kategori seçiniz.")]
    [Display(Name = "Kategori")]
    public int CategoryId { get; set; }

    public List<SelectListItem> Categories { get; set; } = new();
}
