using System.ComponentModel.DataAnnotations;
using BnsDrive.Models;

namespace BnsDrive.ViewModels;

// Araç detay sayfasında araç bilgileri, mevcut yorumlar ve yeni yorum formunu taşır
public class VehicleDetailsViewModel
{
    public Vehicle Vehicle { get; set; } = null!;
    public List<Review> Reviews { get; set; } = new();
    public double AverageRating { get; set; }

    [Required(ErrorMessage = "Puan seçiniz.")]
    [Range(1, 5)]
    public int NewRating { get; set; } = 5;

    [Required(ErrorMessage = "Lütfen yorumunuzu yazınız.")]
    [StringLength(500)]
    public string NewComment { get; set; } = string.Empty;
}
