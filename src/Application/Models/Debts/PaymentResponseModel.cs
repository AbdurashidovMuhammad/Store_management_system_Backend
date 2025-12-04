namespace Application.Models.Debts;

/// <summary>
/// To'lov ma'lumotlarini qaytarish uchun model
/// </summary>
public class PaymentResponseModel
{
    /// <summary>
    /// To'lov IDsi
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Mijoz IDsi
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Mijoz ismi
    /// </summary>
    public string CustomerName { get; set; }

    /// <summary>
    /// Sotuv IDsi
    /// </summary>
    public int SaleId { get; set; }

    /// <summary>
    /// To'lov miqdori
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// To'lov sanasi
    /// </summary>
    public DateTime PaymentDate { get; set; }

    /// <summary>
    /// Izoh
    /// </summary>
    public string Note { get; set; }

    /// <summary>
    /// To'lovdan keyin qolgan qarz
    /// </summary>
    public decimal RemainingDebt { get; set; }
}
