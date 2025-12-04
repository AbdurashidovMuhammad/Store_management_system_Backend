namespace Application.Models.Debts;

/// <summary>
/// Mijoz qarz ma'lumotlarini qaytarish uchun model
/// </summary>
public class CustomerDebtResponseModel
{
    /// <summary>
    /// Mijoz IDsi
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Mijoz ismi
    /// </summary>
    public string CustomerName { get; set; }

    /// <summary>
    /// Mijoz telefon raqami
    /// </summary>
    public string Phone { get; set; }

    /// <summary>
    /// Umumiy qarz miqdori
    /// </summary>
    public decimal TotalDebt { get; set; }

    /// <summary>
    /// Oxirgi to'lov muddati (eng eski qarzning sanasi)
    /// </summary>
    public DateTime? LastDueDate { get; set; }

    /// <summary>
    /// Qarz va to'lovlar tarixi
    /// </summary>
    public List<DebtTransactionModel> Transactions { get; set; } = new();
}
