namespace Core.Entities;

public class Purchase
{
    public int Id { get; set; }
    public int Supplier_Id { get; set; }
    public decimal Total_Cost { get; set; }
    public DateTime Purchase_Date { get; set; }

    public Supplier Supplier { get; set; }
}
