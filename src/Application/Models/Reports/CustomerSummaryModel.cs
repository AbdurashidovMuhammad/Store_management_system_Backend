namespace Application.Models.Reports;

/// <summary>
/// Mijoz bo'yicha oylik sotuv xulosasi modeli
/// </summary>
public class CustomerSummaryModel
{
    /// <summary>
    /// Xaridor ID raqami
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Xaridor ismi
    /// </summary>
    public string CustomerName { get; set; }

    /// <summary>
    /// Xaridor telefon raqami
    /// </summary>
    public string? CustomerPhone { get; set; }

    /// <summary>
    /// Oydagi umumiy sotuvlar summasi
    /// </summary>
    public decimal TotalSalesAmount { get; set; }

    /// <summary>
    /// Oydagi to'langan summa
    /// </summary>
    public decimal TotalPaidAmount { get; set; }

    /// <summary>
    /// Oydagi qarz summasi
    /// </summary>
    public decimal MonthlyDebtAmount { get; set; }

    /// <summary>
    /// Jami qarz (oydagi + oldingi qarzlar)
    /// </summary>
    public decimal TotalDebt { get; set; }

    /// <summary>
    /// Oydagi sotuvlar soni
    /// </summary>
    public int SalesCount { get; set; }

    /// <summary>
    /// Oxirgi sotuv sanasi
    /// </summary>
    public DateTime? LastSaleDate { get; set; }
}
