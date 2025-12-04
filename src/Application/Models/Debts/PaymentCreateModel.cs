using System.ComponentModel.DataAnnotations;

namespace Application.Models.Debts;

/// <summary>
/// Qarz to'lovi yaratish uchun model
/// </summary>
public class PaymentCreateModel
{
    /// <summary>
    /// Sotuv IDsi (qaysi sotuvga to'lov qilinayotgani)
    /// </summary>
    [Required(ErrorMessage = "Sotuv IDsi kiritilishi shart")]
    public int SaleId { get; set; }

    /// <summary>
    /// To'lov miqdori
    /// </summary>
    [Required(ErrorMessage = "To'lov miqdori kiritilishi shart")]
    [Range(0.01, double.MaxValue, ErrorMessage = "To'lov miqdori 0 dan katta bo'lishi kerak")]
    public decimal Amount { get; set; }

    /// <summary>
    /// Izoh
    /// </summary>
    [MaxLength(500, ErrorMessage = "Izoh 500 belgidan oshmasligi kerak")]
    public string Note { get; set; }
}
