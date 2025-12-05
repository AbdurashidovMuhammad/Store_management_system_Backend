namespace Application.Models.Customers;

/// <summary>
/// Customer ma'lumotlarini qaytarish uchun model
/// </summary>
public class CustomerResponseModel
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public decimal Total_Debt { get; set; }
}
