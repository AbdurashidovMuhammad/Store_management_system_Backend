using Application.Models;
using Application.Models.Categories;
using DataAccess.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.Impl;

/// <summary>
/// Kategoriyalar bilan bog'liq operatsiyalarni bajaruvchi servis
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly DatabaseContext _context;

    public CategoryService(DatabaseContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Barcha kategoriyalarni olish
    /// </summary>
    public async Task<ApiResult<List<CategoryResponseModel>>> GetAllCategoriesAsync()
    {
        try
        {
            // Barcha kategoriyalarni database dan olish
            var categories = await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();

            // Category entitylarini CategoryResponseModel ga mapping qilish
            var categoryList = categories.Select(c => new CategoryResponseModel
            {
                Id = c.Id,
                Name = c.Name
            }).ToList();

            return ApiResult<List<CategoryResponseModel>>.Success(categoryList);
        }
        catch (Exception ex)
        {
            return ApiResult<List<CategoryResponseModel>>.Failure(
                new[] { $"Kategoriyalarni olishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// ID bo'yicha kategoriyani olish
    /// </summary>
    public async Task<ApiResult<CategoryResponseModel>> GetCategoryByIdAsync(int id)
    {
        try
        {
            // ID bo'yicha kategoriyani database dan topish
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return ApiResult<CategoryResponseModel>.Failure(
                    new[] { "Kategoriya topilmadi" });
            }

            // Category entityni CategoryResponseModel ga mapping qilish
            var categoryModel = new CategoryResponseModel
            {
                Id = category.Id,
                Name = category.Name
            };

            return ApiResult<CategoryResponseModel>.Success(categoryModel);
        }
        catch (Exception ex)
        {
            return ApiResult<CategoryResponseModel>.Failure(
                new[] { $"Kategoriyani olishda xatolik: {ex.Message}" });
        }
    }
}
