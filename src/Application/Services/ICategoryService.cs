using Application.Models;
using Application.Models.Categories;

namespace Application.Services;

/// <summary>
/// Kategoriyalar bilan bog'liq operatsiyalar uchun interface
/// </summary>
public interface ICategoryService
{
    // Barcha kategoriyalarni olish
    Task<ApiResult<List<CategoryResponseModel>>> GetAllCategoriesAsync();

    // ID bo'yicha kategoriyani olish
    Task<ApiResult<CategoryResponseModel>> GetCategoryByIdAsync(int id);
}
