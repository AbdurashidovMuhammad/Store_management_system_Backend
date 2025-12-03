using Core.Enums;

namespace Core.Entities;

public class Sale
{
    public int Id { get; set; }
    public int User_Id { get; set; }
    public int Customer_Id { get; set; }
    public decimal Total_Amount { get; set; }
    public decimal Paid_Amount { get; set; }
    public decimal Debt_Amount { get; set; }
    public Payment_Method Payment_Method { get; set; }
    public string Note { get; set; }
    public DateTime Sale_Date { get; set; }

    public User User { get; set; }
    public Customer Customer { get; set; }
}
