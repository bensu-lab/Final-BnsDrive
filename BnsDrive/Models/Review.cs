using System.ComponentModel.DataAnnotations;

namespace BnsDrive.Models;

// Araçlara yapılan müşteri yorumları ve yıldız puanları tablosu
public class Review
{
    public int Id { get; set; }

    [Required]
    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    [Required]
    public string AppUserId { get; set; } = string.Empty;
    public AppUser? AppUser { get; set; }

    [Required(ErrorMessage = "Lütfen 1 ile 5 arasında bir puan seçiniz.")]
    [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
    [Display(Name = "Puan")]
    public int Rating { get; set; } = 5;

    [Required(ErrorMessage = "Yorum alanı boş bırakılamaz.")]
    [StringLength(500, ErrorMessage = "Yorum en fazla 500 karakter olabilir.")]
    [Display(Name = "Yorumunuz")]
    public string Comment { get; set; } = string.Empty;

    [Display(Name = "Yorum Tarihi")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
