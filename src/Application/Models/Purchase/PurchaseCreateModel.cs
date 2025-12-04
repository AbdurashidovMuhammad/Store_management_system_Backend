using System.ComponentModel.DataAnnotations;

namespace Application.Models.Purchase;

/// <summary>
/// Yangi xarid yaratish uchun model
/// </summary>
public class PurchaseCreateModel
{
    [Required(ErrorMessage = "Yetkazib beruvchi ID majburiy")]
    [Range(1, int.MaxValue, ErrorMessage = "Yetkazib beruvchi ID 1 dan katta bo'lishi kerak")]
    public int Supplier_Id { get; set; }

    [Required(ErrorMessage = "Mahsulotlar ro'yxati majburiy")]
    [MinLength(1, ErrorMessage = "Kamida 1 ta mahsulot bo'lishi kerak")]
    public List<PurchaseItemCreateModel> Items { get; set; }
}
