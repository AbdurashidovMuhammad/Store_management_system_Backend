using System.ComponentModel.DataAnnotations;
using Core.Enums;

namespace Application.Models.Sale;

/// <summary>
/// Yangi sotuv yaratish uchun model
/// </summary>
public class SaleCreateModel
{
    // Sotuvchi ID raqami
    [Required(ErrorMessage = "Sotuvchi ID majburiy")]
    [Range(1, int.MaxValue, ErrorMessage = "Sotuvchi ID 1 dan katta bo'lishi kerak")]
    public int User_Id { get; set; }

    // Xaridor ID raqami 
    [Range(1, int.MaxValue, ErrorMessage = "Xaridor ID noto'g'ri")]
    public int? Customer_Id { get; set; }

    // Sotilayotgan mahsulotlar ro'yxati
    [Required(ErrorMessage = "Mahsulotlar ro'yxati majburiy")]
    [MinLength(1, ErrorMessage = "Kamida 1 ta mahsulot bo'lishi kerak")]
    public List<SaleItemCreateModel> Items { get; set; }

    // To'langan summa
    [Required(ErrorMessage = "To'langan summa majburiy")]
    [Range(0, double.MaxValue, ErrorMessage = "To'langan summa 0 dan kichik bo'lmasligi kerak")]
    public decimal Paid_Amount { get; set; }

    // To'lov usuli 
    [Required(ErrorMessage = "To'lov usuli majburiy")]
    public Payment_Method Payment_Method { get; set; }

    // Qo'shimcha izoh 
    [MaxLength(500, ErrorMessage = "Izoh 500 belgidan oshmasligi kerak")]
    public string? Note { get; set; }
}
