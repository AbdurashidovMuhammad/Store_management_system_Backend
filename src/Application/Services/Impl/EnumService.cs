using Application.Models;
using Application.Models.Enums;
using Core.Enums;
using System.ComponentModel;
using System.Reflection;

namespace Application.Services.Impl;

/// <summary>
/// Enum qiymatlarini olish uchun servis
/// </summary>
public class EnumService : IEnumService
{
    /// <summary>
    /// Barcha Unit (o'lchov birligi) qiymatlarini olish
    /// </summary>
    public ApiResult<List<EnumValueModel>> GetUnits()
    {
        try
        {
            var units = GetEnumValues<Unit>();
            return ApiResult<List<EnumValueModel>>.Success(units);
        }
        catch (Exception ex)
        {
            return ApiResult<List<EnumValueModel>>.Failure(
                new[] { $"O'lchov birliklarini olishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Barcha Role (foydalanuvchi rollari) qiymatlarini olish
    /// </summary>
    public ApiResult<List<EnumValueModel>> GetRoles()
    {
        try
        {
            var roles = GetEnumValues<Role>();
            return ApiResult<List<EnumValueModel>>.Success(roles);
        }
        catch (Exception ex)
        {
            return ApiResult<List<EnumValueModel>>.Failure(
                new[] { $"Rollarni olishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Barcha Payment_Method (to'lov usullari) qiymatlarini olish
    /// </summary>
    public ApiResult<List<EnumValueModel>> GetPaymentMethods()
    {
        try
        {
            var paymentMethods = GetEnumValues<Payment_Method>();
            return ApiResult<List<EnumValueModel>>.Success(paymentMethods);
        }
        catch (Exception ex)
        {
            return ApiResult<List<EnumValueModel>>.Failure(
                new[] { $"To'lov usullarini olishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Enum qiymatlarini olish uchun umumiy metod
    /// </summary>
    private List<EnumValueModel> GetEnumValues<TEnum>() where TEnum : Enum
    {
        var enumType = typeof(TEnum);
        var values = Enum.GetValues(enumType);

        var result = new List<EnumValueModel>();

        foreach (var value in values)
        {
            var name = value.ToString();
            var numericValue = (int)value;
            var description = GetEnumDescription(enumType, name);

            result.Add(new EnumValueModel
            {
                Value = numericValue,
                Name = name,
                Description = description
            });
        }

        return result;
    }

    /// <summary>
    /// Enum qiymatining tavsifini olish (XML summary dan)
    /// </summary>
    private string GetEnumDescription(Type enumType, string enumName)
    {
        try
        {
            var memberInfo = enumType.GetMember(enumName).FirstOrDefault();
            if (memberInfo == null)
                return enumName;

            // XML summary ni olish uchun Description attribute ishlatamiz
            var descriptionAttribute = memberInfo.GetCustomAttribute<DescriptionAttribute>();
            if (descriptionAttribute != null)
                return descriptionAttribute.Description;

            // Agar Description attribute bo'lmasa, enum nomini qaytaramiz
            return enumName;
        }
        catch
        {
            return enumName;
        }
    }
}
