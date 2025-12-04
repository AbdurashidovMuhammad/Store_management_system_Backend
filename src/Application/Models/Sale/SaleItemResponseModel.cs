namespace Application.Models.Sale;

/// <summary>
/// Sotuv elementi ma'lumotlarini qaytarish uchun model
/// </summary>
public class SaleItemResponseModel
{
    /// <summary>
    /// Sotuv elementi ID raqami
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Mahsulot ID raqami
    /// </summary>
    public int Product_Id { get; set; }

    /// <summary>
    /// Mahsulot nomi
    /// </summary>
    public string ProductName { get; set; }

    /// <summary>
    /// Sotilgan miqdor
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Bir dona mahsulotning narxi
    /// </summary>
    public decimal Unit_Price { get; set; }

    /// <summary>
    /// Jami summa (Quantity * Unit_Price)
    /// </summary>
    public decimal Total_Price { get; set; }
}
