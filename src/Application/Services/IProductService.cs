using Application.Models;
using Application.Models.Products;

namespace Application.Services;

/// <summary>
/// Mahsulotlar bilan bog'liq operatsiyalar uchun interface
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Barcha mahsulotlarni olish
    /// </summary>
    Task<ApiResult<List<ProductGetModel>>> GetAllProductsAsync();

    /// <summary>
    /// ID bo'yicha mahsulotni olish
    /// </summary>
    Task<ApiResult<ProductResponseModel>> GetProductByIdAsync(int id);

    /// <summary>
    /// Yangi mahsulot yaratish
    /// </summary>
    Task<ApiResult<ProductResponseModel>> CreateProductAsync(ProductCreateModel model);

    /// <summary>
    /// Mahsulotni yangilash
    /// </summary>
    Task<ApiResult<ProductResponseModel>> UpdateProductAsync(int id, ProductUpdateModel model);

    /// <summary>
    /// Mahsulotni o'chirish
    /// </summary>
    Task<ApiResult<bool>> DeleteProductAsync(int id);
}
