using Core.Enums;

namespace Application.Models.Debts;

/// <summary>
/// Qarz yoki to'lov tranzaksiya ma'lumotlari
/// </summary>
public class DebtTransactionModel
{
    /// <summary>
    /// Tranzaksiya IDsi
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Tranzaksiya turi (Sale yoki Payment)
    /// </summary>
    public TransactionType Type { get; set; }

    /// <summary>
    /// Sotuv IDsi (agar sotuv bo'lsa)
    /// </summary>
    public int? SaleId { get; set; }

    /// <summary>
    /// To'lov IDsi (agar to'lov bo'lsa)
    /// </summary>
    public int? PaymentId { get; set; }

    /// <summary>
    /// Qarz miqdori (sotuv uchun musbat)
    /// </summary>
    public decimal DebtAmount { get; set; }

    /// <summary>
    /// To'langan miqdor
    /// </summary>
    public decimal PaidAmount { get; set; }

    /// <summary>
    /// To'lov usuli
    /// </summary>
    public Payment_Method? PaymentMethod { get; set; }

    /// <summary>
    /// Tranzaksiya sanasi
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Izoh
    /// </summary>
    public string Note { get; set; }
}

/// <summary>
/// Tranzaksiya turlari
/// </summary>
public enum TransactionType
{
    /// <summary>
    /// Sotuv - qarz qo'shiladi
    /// </summary>
    Sale,

    /// <summary>
    /// To'lov - qarz kamayadi
    /// </summary>
    Payment
}
