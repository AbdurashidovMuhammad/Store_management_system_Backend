namespace Application.Models.Reports;

/// <summary>
/// Mijoz bo'yicha oylik sotuv xulosasi modeli
/// </summary>
public class CustomerSummaryModel
{
    // Xaridor ID raqami
    public int CustomerId { get; set; }

    // Xaridor ismi
    public string CustomerName { get; set; }

    // Xaridor telefon raqami
    public string? CustomerPhone { get; set; }

    // Oydagi umumiy sotuvlar summasi
    public decimal TotalSalesAmount { get; set; }

    // Oydagi to'langan summa
    public decimal TotalPaidAmount { get; set; }

    // Oydagi qarz summasi
    public decimal MonthlyDebtAmount { get; set; }

    //Jami qarz 
    public decimal TotalDebt { get; set; }

    // Oydagi sotuvlar soni
    public int SalesCount { get; set; }

    // Oxirgi sotuv sanasi
    public DateTime? LastSaleDate { get; set; }
}
