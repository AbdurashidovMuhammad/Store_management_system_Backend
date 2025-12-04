namespace Application.Models.Purchase;

/// <summary>
/// Xarid ma'lumotlarini qaytarish uchun model
/// </summary>
public class PurchaseResponseModel
{
    public int Id { get; set; }
    public int Supplier_Id { get; set; }
    public string SupplierName { get; set; }
    public decimal Total_Cost { get; set; }
    public DateTime Purchase_Date { get; set; }
    public List<PurchaseItemResponseModel> Items { get; set; }
}
