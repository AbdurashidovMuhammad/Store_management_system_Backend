namespace Core.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category_Id { get; set; }
    public decimal Buy_Price { get; set; }
    public decimal Sell_Price { get; set; }
    public int Stock_Quantity { get; set; }
    public decimal Unit { get; set; }
    public DateTime Created_At { get; set; }
    public DateTime Updated_At { get; set; }

    public Category Category { get; set; }
}
