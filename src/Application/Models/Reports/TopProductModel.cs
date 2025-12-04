namespace Application.Models.Reports;

/// <summary>
/// Eng ko'p sotilgan mahsulotlar modeli
/// </summary>
public class TopProductModel
{
    /// <summary>
    /// Mahsulot ID raqami
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Mahsulot nomi
    /// </summary>
    public string ProductName { get; set; }

    /// <summary>
    /// Kategoriya nomi
    /// </summary>
    public string CategoryName { get; set; }

    /// <summary>
    /// Jami sotilgan miqdor
    /// </summary>
    public decimal TotalQuantitySold { get; set; }

    /// <summary>
    /// Jami sotuv summasi (daromad)
    /// </summary>
    public decimal TotalRevenue { get; set; }

    /// <summary>
    /// Sotuvlar soni (necha marta sotilgan)
    /// </summary>
    public int SalesCount { get; set; }

    /// <summary>
    /// Hozirgi stok miqdori
    /// </summary>
    public int CurrentStock { get; set; }

    /// <summary>
    /// Sotish narxi
    /// </summary>
    public decimal SellPrice { get; set; }
}
