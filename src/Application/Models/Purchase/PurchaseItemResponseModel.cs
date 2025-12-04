namespace Application.Models.Purchase;

/// <summary>
/// Xarid ichidagi har bir mahsulot uchun javob modeli
/// </summary>
public class PurchaseItemResponseModel
{
    public int Id { get; set; }
    public int Product_Id { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal Buy_Price { get; set; }
    public decimal SubTotal { get; set; } // Quantity * Buy_Price
}
