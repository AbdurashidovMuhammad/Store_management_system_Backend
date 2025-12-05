using Application.Models;
using Application.Models.Enums;

namespace Application.Services;

/// <summary>
/// Enum qiymatlarini olish uchun interface
/// </summary>
public interface IEnumService
{
    // Barcha Unit (o'lchov birligi) qiymatlarini olish
    ApiResult<List<EnumValueModel>> GetUnits();

    // Barcha Role qiymatlarini olish
    ApiResult<List<EnumValueModel>> GetRoles();

    // Barcha Payment_Method qiymatlarini olish
    ApiResult<List<EnumValueModel>> GetPaymentMethods();
}
