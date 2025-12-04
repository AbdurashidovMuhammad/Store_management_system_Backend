using Core.Enums;

namespace Application.Models.Sale;

/// <summary>
/// Sotuv ma'lumotlarini qaytarish uchun model
/// </summary>
public class SaleResponseModel
{
    /// <summary>
    /// Sotuv ID raqami
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Sotuvchi (User) ID raqami
    /// </summary>
    public int User_Id { get; set; }

    /// <summary>
    /// Sotuvchi ismi
    /// </summary>
    public string SellerName { get; set; }

    /// <summary>
    /// Xaridor ID raqami
    /// </summary>
    public int? Customer_Id { get; set; }

    /// <summary>
    /// Xaridor ismi
    /// </summary>
    public string? CustomerName { get; set; }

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
    /// To'lov usuli
    /// </summary>
    public Payment_Method Payment_Method { get; set; }

    /// <summary>
    /// Qo'shimcha izoh
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// Sotuv sanasi
    /// </summary>
    public DateTime Sale_Date { get; set; }

    /// <summary>
    /// Sotilgan mahsulotlar ro'yxati
    /// </summary>
    public List<SaleItemResponseModel> Items { get; set; }
}
