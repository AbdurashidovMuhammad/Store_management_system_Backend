using System.ComponentModel.DataAnnotations;

namespace Application.Models.Sale;

/// <summary>
/// Sotuv elementini yaratish uchun model
/// </summary>
public class SaleItemCreateModel
{
    /// <summary>
    /// Mahsulot ID raqami
    /// </summary>
    [Required(ErrorMessage = "Mahsulot ID majburiy")]
    [Range(1, int.MaxValue, ErrorMessage = "Mahsulot ID 1 dan katta bo'lishi kerak")]
    public int Product_Id { get; set; }

    /// <summary>
    /// Sotilayotgan mahsulot miqdori
    /// </summary>
    [Required(ErrorMessage = "Miqdor majburiy")]
    [Range(1, int.MaxValue, ErrorMessage = "Miqdor 1 dan katta bo'lishi kerak")]
    public int Quantity { get; set; }

    /// <summary>
    /// Bir dona mahsulotning narxi (ixtiyoriy, agar berilmasa product dan olinadi)
    /// </summary>
    [Range(0.01, double.MaxValue, ErrorMessage = "Narx 0 dan katta bo'lishi kerak")]
    public decimal? Unit_Price { get; set; }
}
