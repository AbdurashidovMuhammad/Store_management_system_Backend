using System.ComponentModel.DataAnnotations;

namespace Application.Models.Purchase;

/// <summary>
/// Xarid qilish vaqtida har bir mahsulot uchun model
/// </summary>
public class PurchaseItemCreateModel
{
    [Required(ErrorMessage = "Mahsulot ID majburiy")]
    [Range(1, int.MaxValue, ErrorMessage = "Mahsulot ID 1 dan katta bo'lishi kerak")]
    public int Product_Id { get; set; }

    [Required(ErrorMessage = "Miqdor majburiy")]
    [Range(1, int.MaxValue, ErrorMessage = "Miqdor 1 dan katta bo'lishi kerak")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Sotib olish narxi majburiy")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Sotib olish narxi 0 dan katta bo'lishi kerak")]
    public decimal Buy_Price { get; set; }
}
