namespace Application.Models.Reports;

/// <summary>
/// Oylik hisobot modeli - umumiy sotuvlar, daromadlar va xarajatlar
/// </summary>
public class MonthlyReportModel
{
    /// <summary>
    /// Yil
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Oy (1-12)
    /// </summary>
    public int Month { get; set; }

    /// <summary>
    /// Oydagi umumiy sotilgan mahsulotlar miqdori
    /// </summary>
    public decimal TotalQuantitySold { get; set; }

    /// <summary>
    /// Oydagi umumiy sotuv summasi (daromad)
    /// </summary>
    public decimal TotalRevenue { get; set; }

    /// <summary>
    /// Oydagi umumiy xarid summasi (xarajat)
    /// </summary>
    public decimal TotalExpenses { get; set; }

    /// <summary>
    /// Sof foyda (daromad - xarajat)
    /// </summary>
    public decimal NetProfit { get; set; }

    /// <summary>
    /// Oydagi sotuvlar soni
    /// </summary>
    public int TotalSalesCount { get; set; }

    /// <summary>
    /// Oydagi to'langan summa
    /// </summary>
    public decimal TotalPaidAmount { get; set; }

    /// <summary>
    /// Oydagi qarz summasi
    /// </summary>
    public decimal TotalDebtAmount { get; set; }

    /// <summary>
    /// O'rtacha sotuv summasi
    /// </summary>
    public decimal AverageSaleAmount { get; set; }
}
