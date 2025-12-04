namespace Application.Models.Sale;

/// <summary>
/// Sotuv yaratilgandan keyin qaytariladigan model
/// </summary>
public class SaleCreateResponseModel
{
    /// <summary>
    /// Yaratilgan sotuv ID raqami
    /// </summary>
    public int SaleId { get; set; }

    /// <summary>
    /// Jami summa
    /// </summary>
    public decimal Total_Amount { get; set; }

    /// <summary>
    /// To'langan summa
    /// </summary>
    public decimal Paid_Amount { get; set; }

    /// <summary>
    /// Qarz summasi
    /// </summary>
    public decimal Debt_Amount { get; set; }

    /// <summary>
    /// Sotuv sanasi
    /// </summary>
    public DateTime Sale_Date { get; set; }

    /// <summary>
    /// Xabar (masalan: qarz qolganligi haqida ogohlantirish)
    /// </summary>
    public string? Message { get; set; }
}
