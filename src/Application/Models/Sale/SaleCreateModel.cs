using System.ComponentModel.DataAnnotations;
using Core.Enums;

namespace Application.Models.Sale;

/// <summary>
/// Yangi sotuv yaratish uchun model
/// </summary>
public class SaleCreateModel
{
    /// <summary>
    /// Sotuvchi (User) ID raqami
    /// </summary>
    [Required(ErrorMessage = "Sotuvchi ID majburiy")]
    [Range(1, int.MaxValue, ErrorMessage = "Sotuvchi ID 1 dan katta bo'lishi kerak")]
    public int User_Id { get; set; }

    /// <summary>
    /// Xaridor ID raqami (ixtiyoriy)
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Xaridor ID noto'g'ri")]
    public int? Customer_Id { get; set; }

    /// <summary>
    /// Sotilayotgan mahsulotlar ro'yxati
    /// </summary>
    [Required(ErrorMessage = "Mahsulotlar ro'yxati majburiy")]
    [MinLength(1, ErrorMessage = "Kamida 1 ta mahsulot bo'lishi kerak")]
    public List<SaleItemCreateModel> Items { get; set; }

    /// <summary>
    /// To'langan summa
    /// </summary>
    [Required(ErrorMessage = "To'langan summa majburiy")]
    [Range(0, double.MaxValue, ErrorMessage = "To'langan summa 0 dan kichik bo'lmasligi kerak")]
    public decimal Paid_Amount { get; set; }

    /// <summary>
    /// To'lov usuli (naqd, karta, transfer)
    /// </summary>
    [Required(ErrorMessage = "To'lov usuli majburiy")]
    public Payment_Method Payment_Method { get; set; }

    /// <summary>
    /// Qo'shimcha izoh (ixtiyoriy)
    /// </summary>
    [MaxLength(500, ErrorMessage = "Izoh 500 belgidan oshmasligi kerak")]
    public string? Note { get; set; }
}
