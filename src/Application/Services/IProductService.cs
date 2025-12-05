using Application.Models;
using Application.Models.Products;

namespace Application.Services;

/// <summary>
/// Mahsulotlar bilan bog'liq operatsiyalar uchun interface
/// </summary>
public interface IProductService
{
    // Barcha mahsulotlarni olish
    Task<ApiResult<List<ProductGetModel>>> GetAllProductsAsync();

    // ID bo'yicha mahsulotni olish
    Task<ApiResult<ProductResponseModel>> GetProductByIdAsync(int id);

    // Yangi mahsulot yaratish
    Task<ApiResult<ProductResponseModel>> CreateProductAsync(ProductCreateModel model);

    // Mahsulotni yangilash
    Task<ApiResult<ProductResponseModel>> UpdateProductAsync(int id, ProductUpdateModel model);

    // Mahsulotni o'chirish
    Task<ApiResult<bool>> DeleteProductAsync(int id);
}
