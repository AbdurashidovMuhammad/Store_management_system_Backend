namespace Application.Models.Debts;

/// <summary>
/// Mijoz qarz ma'lumotlarini qaytarish uchun model
/// </summary>
public class CustomerDebtResponseModel
{
    // Mijoz IDsi
    public int CustomerId { get; set; }

    // Mijoz ismi
    public string CustomerName { get; set; }

    // Mijoz telefon raqami
    public string Phone { get; set; }

    // Umumiy qarz miqdori
    public decimal TotalDebt { get; set; }

    // Oxirgi to'lov muddati 
    public DateTime? LastDueDate { get; set; }

    // Qarz va to'lovlar tarixi
    public List<DebtTransactionModel> Transactions { get; set; } = new();
}
