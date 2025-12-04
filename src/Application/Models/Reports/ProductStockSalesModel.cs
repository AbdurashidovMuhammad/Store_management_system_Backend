namespace Application.Models.Reports;

/// <summary>
/// Har bir mahsulot bo'yicha stok va sotuvlar modeli
/// </summary>
public class ProductStockSalesModel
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
    /// Hozirgi stok miqdori
    /// </summary>
    public int CurrentStock { get; set; }

    /// <summary>
    /// Oydagi sotilgan miqdor
    /// </summary>
    public decimal MonthlySoldQuantity { get; set; }

    /// <summary>
    /// Oydagi sotuv summasi
    /// </summary>
    public decimal MonthlyRevenue { get; set; }

    /// <summary>
    /// Sotish narxi
    /// </summary>
    public decimal SellPrice { get; set; }

    /// <summary>
    /// Xarid narxi
    /// </summary>
    public decimal BuyPrice { get; set; }

    /// <summary>
    /// Oydagi sof foyda (sotish - xarid)
    /// </summary>
    public decimal MonthlyProfit { get; set; }
}
