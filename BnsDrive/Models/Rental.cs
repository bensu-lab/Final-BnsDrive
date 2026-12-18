using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BnsDrive.Models;

// Kiralama durumlarını sabit metin yerine enum ile tutarak yazım hatası riskini önlüyoruz.
public enum RentalStatus
{
    [Display(Name = "Beklemede")]
    Pending = 0,

    [Display(Name = "Onaylandı")]
    Approved = 1,

    [Display(Name = "Reddedildi")]
    Rejected = 2,

    [Display(Name = "İptal Edildi")]
    Cancelled = 3
}

// Kiralama / Rezervasyon kayıtları tablosu
public class Rental
{
    public int Id { get; set; }

    // Kiralayan kullanıcı (Foreign Key)
    [Required]
    public string AppUserId { get; set; } = string.Empty;
    public AppUser? AppUser { get; set; }

    // Kiralanan araç (Foreign Key)
    [Required]
    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    [Required(ErrorMessage = "Alış tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Alış Tarihi")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "Teslim tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Teslim Tarihi")]
    public DateTime EndDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Toplam Tutar (₺)")]
    public decimal TotalPrice { get; set; }

    [Display(Name = "Durum")]
    public RentalStatus Status { get; set; } = RentalStatus.Pending;

    [StringLength(300)]
    [Display(Name = "Müşteri Notu")]
    public string? Notes { get; set; }

    [Display(Name = "Talep Tarihi")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
