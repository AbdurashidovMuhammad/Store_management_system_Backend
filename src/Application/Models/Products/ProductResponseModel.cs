using Core.Enums;

namespace Application.Models.Products;

/// <summary>
/// Mahsulot ma'lumotlarini qaytarish uchun model 
/// </summary>
public class ProductResponseModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Category_Id { get; set; }
    public string? Category_Name { get; set; }
    public decimal Buy_Price { get; set; }
    public decimal Sell_Price { get; set; }
    public int Stock_Quantity { get; set; }
    public Unit Unit { get; set; }
    public DateTime Created_At { get; set; }
    public DateTime Updated_At { get; set; }
}
