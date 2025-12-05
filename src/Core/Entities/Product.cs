using Core.Enums;

namespace Core.Entities;

/// <summary>
/// Mahsulot ma'lumotlari
/// </summary>
public class Product
{
    // ID
    public int Id { get; set; }

    // Mahsulot nomi 
    public string Name { get; set; }

    // Mahsulot kategoriyasi ID si 
    public int CategoryId { get; set; }

    // Mahsulotning sotib olingan narxi 
    public decimal Buy_Price { get; set; }

    // Mahsulotning sotish narxi 
    public decimal Sell_Price { get; set; }

    // Omborda mavjud mahsulot miqdori (dona, kg, litr)
    public int Stock_Quantity { get; set; }

    // O'lchov birligi (Dona, Kg, Litr)
    public Unit Unit { get; set; }

    // Mahsulot yaratilgan vaqt 
    public DateTime Created_At { get; set; }

    // Mahsulot oxirgi yangilangan vaqt 
    public DateTime Updated_At { get; set; }

    // Mahsulot kategoriyasi (Navigation Property)
    public Category Category { get; set; }
}
