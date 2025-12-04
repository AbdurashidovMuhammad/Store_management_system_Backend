namespace Core.Entities;

public class Purchase
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public decimal Total_Cost { get; set; }
    public DateTime Purchase_Date { get; set; }

    // Navigation properties
    public Supplier Supplier { get; set; }
    public ICollection<Purchase_Item> Purchase_Items { get; set; }
}
