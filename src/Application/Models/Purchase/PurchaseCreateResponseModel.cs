namespace Application.Models.Purchase;

/// <summary>
/// Xarid yaratilgandan keyin qaytariladigan javob modeli
/// </summary>
public class PurchaseCreateResponseModel
{
    public int PurchaseId { get; set; }
    public decimal TotalCost { get; set; }
    public DateTime PurchaseDate { get; set; }
}
