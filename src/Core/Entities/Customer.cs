namespace Core.Entities;

public class Customer
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public decimal Total_Debt { get; set; } = 0;

    // Navigation property
    public User? User { get; set; }
}
