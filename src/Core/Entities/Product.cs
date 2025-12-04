using Core.Enums;

namespace Core.Entities;

/// <summary>
/// Mahsulot ma'lumotlari
/// </summary>
public class Product
{
    /// <summary>
    /// Mahsulotning unikal identifikatori (ID)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Mahsulot nomi (masalan: "Samsung Galaxy S24", "Coca-Cola 1.5L")
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Mahsulot kategoriyasi ID si (Foreign Key - Categories jadvaliga bog'lanadi)
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Mahsulotning sotib olingan narxi (zakupka narxi)
    /// </summary>
    public decimal Buy_Price { get; set; }

    /// <summary>
    /// Mahsulotning sotish narxi (chegirma narxi)
    /// </summary>
    public decimal Sell_Price { get; set; }

    /// <summary>
    /// Omborda mavjud mahsulot miqdori (dona, kg, litr va hokazo)
    /// </summary>
    public int Stock_Quantity { get; set; }

    /// <summary>
    /// O'lchov birligi (Dona, Kg, Litr, Metr, Quti, Paket, Shisha, Gramm, Oram, Juft)
    /// </summary>
    public Unit Unit { get; set; }

    /// <summary>
    /// Mahsulot yaratilgan vaqt (UTC)
    /// </summary>
    public DateTime Created_At { get; set; }

    /// <summary>
    /// Mahsulot oxirgi yangilangan vaqt (UTC)
    /// </summary>
    public DateTime Updated_At { get; set; }

    /// <summary>
    /// Mahsulot kategoriyasi (Navigation Property)
    /// </summary>
    public Category Category { get; set; }
}
