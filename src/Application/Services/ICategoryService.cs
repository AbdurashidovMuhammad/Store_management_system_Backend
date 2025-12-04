using Application.Models;
using Application.Models.Categories;

namespace Application.Services;

/// <summary>
/// Kategoriyalar bilan bog'liq operatsiyalar uchun interface
/// </summary>
public interface ICategoryService
{
    /// <summary>
    /// Barcha kategoriyalarni olish
    /// </summary>
    Task<ApiResult<List<CategoryResponseModel>>> GetAllCategoriesAsync();

    /// <summary>
    /// ID bo'yicha kategoriyani olish
    /// </summary>
    Task<ApiResult<CategoryResponseModel>> GetCategoryByIdAsync(int id);
}
