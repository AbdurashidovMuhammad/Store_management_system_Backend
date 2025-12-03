namespace Core.Entities;

public class Sale_Item
{
    public int Id { get; set; }
    public int Sale_Id { get; set; }
    public int Product_Id { get; set; }
    public int Quantity { get; set; }
    public decimal Unit_Price { get; set; }
    public decimal Total_Price { get; set; }

    public Sale Sale { get; set; }
    public Product Product { get; set; }
}
