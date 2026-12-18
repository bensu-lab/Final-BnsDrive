using System.ComponentModel.DataAnnotations;
using BnsDrive.Models;

namespace BnsDrive.ViewModels;

// Kullanıcı araç detayından kiralama talebi oluştururken kullanılan ViewModel
public class RentalCreateViewModel
{
    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    [Required(ErrorMessage = "Alış tarihi seçiniz.")]
    [DataType(DataType.Date)]
    [Display(Name = "Alış Tarihi")]
    public DateTime StartDate { get; set; } = DateTime.Today.AddDays(1);

    [Required(ErrorMessage = "Teslim tarihi seçiniz.")]
    [DataType(DataType.Date)]
    [Display(Name = "Teslim Tarihi")]
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(3);

    [StringLength(300)]
    [Display(Name = "Özel Notunuz (Opsiyonel)")]
    public string? Notes { get; set; }
}
