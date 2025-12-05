using System.ComponentModel.DataAnnotations;

namespace Application.Models.Debts;

/// <summary>
/// Qarz to'lovi yaratish uchun model
/// </summary>
public class PaymentCreateModel
{
    // Sotuv IDsi 
    [Required(ErrorMessage = "Sotuv IDsi kiritilishi shart")]
    public int SaleId { get; set; }

    // To'lov miqdori
    [Required(ErrorMessage = "To'lov miqdori kiritilishi shart")]
    [Range(0.01, double.MaxValue, ErrorMessage = "To'lov miqdori 0 dan katta bo'lishi kerak")]
    public decimal Amount { get; set; }

    // Izoh
    [MaxLength(500, ErrorMessage = "Izoh 500 belgidan oshmasligi kerak")]
    public string Note { get; set; }
}
