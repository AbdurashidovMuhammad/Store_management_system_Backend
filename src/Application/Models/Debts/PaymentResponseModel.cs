namespace Application.Models.Debts;

/// <summary>
/// To'lov ma'lumotlarini qaytarish uchun model
/// </summary>
public class PaymentResponseModel
{
    // To'lov IDsi
    public int Id { get; set; }

    // Mijoz IDsi
    public int CustomerId { get; set; }

    // Mijoz ismi
    public string CustomerName { get; set; }

    // Sotuv IDsi
    public int SaleId { get; set; }

    // To'lov miqdori
    public decimal Amount { get; set; }

    // To'lov sanasi
    public DateTime PaymentDate { get; set; }

    // Izoh
    public string Note { get; set; }

    // To'lovdan keyin qolgan qarz
    public decimal RemainingDebt { get; set; }
}
