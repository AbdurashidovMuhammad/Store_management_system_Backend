using System.ComponentModel.DataAnnotations;
using Core.Enums;

namespace Application.Models.Products;

/// <summary>
/// Yangi mahsulot yaratish uchun model
/// </summary>
public class ProductCreateModel
{
    [Required(ErrorMessage = "Mahsulot nomi majburiy")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Mahsulot nomi 2 dan 200 gacha belgi bo'lishi kerak")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Kategoriya majburiy")]
    public int Category_Id { get; set; }

    [Required(ErrorMessage = "Sotib olish narxi majburiy")]
    [Range(0, double.MaxValue, ErrorMessage = "Sotib olish narxi 0 dan katta bo'lishi kerak")]
    public decimal Buy_Price { get; set; }

    [Required(ErrorMessage = "Sotish narxi majburiy")]
    [Range(0, double.MaxValue, ErrorMessage = "Sotish narxi 0 dan katta bo'lishi kerak")]
    public decimal Sell_Price { get; set; }

    [Required(ErrorMessage = "Ombordagi miqdor majburiy")]
    [Range(0, int.MaxValue, ErrorMessage = "Ombordagi miqdor 0 dan katta yoki teng bo'lishi kerak")]
    public int Stock_Quantity { get; set; }

    [Required(ErrorMessage = "O'lchov birligi majburiy")]
    public Unit Unit { get; set; }
}
