namespace Application.Models.Enums;

/// <summary>
/// Enum qiymatini qaytarish uchun model
/// </summary>
public class EnumValueModel
{
    /// <summary>
    /// Enum qiymati (raqam)
    /// </summary>
    public int Value { get; set; }

    /// <summary>
    /// Enum nomi (string)
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Enum tavsifi (agar mavjud bo'lsa)
    /// </summary>
    public string Description { get; set; }
}
