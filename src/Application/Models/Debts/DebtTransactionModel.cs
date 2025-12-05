using Core.Enums;

namespace Application.Models.Debts;

/// <summary>
/// Qarz yoki to'lov tranzaksiya ma'lumotlari
/// </summary>
public class DebtTransactionModel
{
    // Tranzaksiya IDsi
    public int Id { get; set; }

    // Tranzaksiya turi 
    public TransactionType Type { get; set; }

    // Sotuv IDsi 
    public int? SaleId { get; set; }

    // To'lov IDsi
    public int? PaymentId { get; set; }

    // Qarz miqdori 
    public decimal DebtAmount { get; set; }

    // To'langan miqdor
    public decimal PaidAmount { get; set; }

    // To'lov usuli
    public Payment_Method? PaymentMethod { get; set; }

    // Tranzaksiya sanasi
    public DateTime Date { get; set; }

    // Izoh
    public string Note { get; set; }
}

/// <summary>
/// Tranzaksiya turlari
/// </summary>
public enum TransactionType
{
    // Sotuv
    Sale,

    // To'lov 
    Payment
}
