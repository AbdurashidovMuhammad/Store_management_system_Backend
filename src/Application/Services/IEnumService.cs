using Application.Models;
using Application.Models.Enums;

namespace Application.Services;

/// <summary>
/// Enum qiymatlarini olish uchun interface
/// </summary>
public interface IEnumService
{
    /// <summary>
    /// Barcha Unit (o'lchov birligi) qiymatlarini olish
    /// </summary>
    ApiResult<List<EnumValueModel>> GetUnits();

    /// <summary>
    /// Barcha Role (foydalanuvchi rollari) qiymatlarini olish
    /// </summary>
    ApiResult<List<EnumValueModel>> GetRoles();

    /// <summary>
    /// Barcha Payment_Method (to'lov usullari) qiymatlarini olish
    /// </summary>
    ApiResult<List<EnumValueModel>> GetPaymentMethods();
}
