namespace Core.Entities;

public class Payment
{
    public int Id { get; set; }
    public int Customer_Id { get; set; }
    public int Sale_Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime Payment_Date { get; set; }
    public string Note { get; set; }

    public Customer Customer { get; set; }
    public Sale Sale { get; set; }
}
