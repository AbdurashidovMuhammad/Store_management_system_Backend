namespace Core.Entities;

public class Purchase_Item
{
    public int Id { get; set; }
    public int PurchaseId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal Buy_Price { get; set; }

    public Purchase Purchase { get; set; }
    public Product Product { get; set; }
}
