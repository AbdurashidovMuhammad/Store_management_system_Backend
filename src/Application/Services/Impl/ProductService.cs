using Application.Models;
using Application.Models.Products;
using Core.Entities;
using DataAccess.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.Impl;

/// <summary>
/// Mahsulotlar bilan bog'liq operatsiyalarni bajaruvchi servis
/// </summary>
public class ProductService : IProductService
{
    private readonly DatabaseContext _context;

    public ProductService(DatabaseContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Barcha mahsulotlarni olish
    /// </summary>
    public async Task<ApiResult<List<ProductGetModel>>> GetAllProductsAsync()
    {
        try
        {
            // Barcha mahsulotlarni database dan olish
            var products = await _context.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.Created_At)
                .ToListAsync();

            // Product entitylarini ProductGetModel ga mapping qilish
            var productList = products.Select(p => new ProductGetModel
            {
                Id = p.Id,
                Name = p.Name,
                Category_Id = p.CategoryId,
                Category_Name = p.Category?.Name,
                Buy_Price = p.Buy_Price,
                Sell_Price = p.Sell_Price,
                Stock_Quantity = p.Stock_Quantity,
                Unit = p.Unit,
                Created_At = p.Created_At,
                Updated_At = p.Updated_At
            }).ToList();

            return ApiResult<List<ProductGetModel>>.Success(productList);
        }
        catch (Exception ex)
        {
            return ApiResult<List<ProductGetModel>>.Failure(
                new[] { $"Mahsulotlarni olishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// ID bo'yicha mahsulotni olish
    /// </summary>
    public async Task<ApiResult<ProductResponseModel>> GetProductByIdAsync(int id)
    {
        try
        {
            // ID bo'yicha mahsulotni database dan topish 
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return ApiResult<ProductResponseModel>.Failure(
                    new[] { "Mahsulot topilmadi" });
            }

            // Product entityni ProductResponseModel ga mapping qilish
            var productModel = new ProductResponseModel
            {
                Id = product.Id,
                Name = product.Name,
                Category_Id = product.CategoryId,
                Category_Name = product.Category?.Name,
                Buy_Price = product.Buy_Price,
                Sell_Price = product.Sell_Price,
                Stock_Quantity = product.Stock_Quantity,
                Unit = product.Unit,
                Created_At = product.Created_At,
                Updated_At = product.Updated_At
            };

            return ApiResult<ProductResponseModel>.Success(productModel);
        }
        catch (Exception ex)
        {
            return ApiResult<ProductResponseModel>.Failure(
                new[] { $"Mahsulotni olishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Yangi mahsulot yaratish
    /// </summary>
    public async Task<ApiResult<ProductResponseModel>> CreateProductAsync(ProductCreateModel model)
    {
        try
        {
            // Kategoriya mavjudligini tekshirish
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == model.Category_Id);

            if (!categoryExists)
            {
                return ApiResult<ProductResponseModel>.Failure(
                    new[] { "Kategoriya topilmadi. Iltimos, mavjud kategoriyani tanlang" });
            }

            // Xuddi shu nomdagi mahsulot mavjudligini tekshirish
            var existingProduct = await _context.Products
                .FirstOrDefaultAsync(p => p.Name == model.Name);

            if (existingProduct != null)
            {
                return ApiResult<ProductResponseModel>.Failure(
                    new[] { "Bu nomdagi mahsulot allaqachon mavjud" });
            }

            // Yangi mahsulot yaratish
            var product = new Product
            {
                Name = model.Name,
                CategoryId = model.Category_Id,
                Buy_Price = model.Buy_Price,
                Sell_Price = model.Sell_Price,
                Stock_Quantity = model.Stock_Quantity,
                Unit = model.Unit,
                Created_At = DateTime.UtcNow,
                Updated_At = DateTime.UtcNow
            };

            // Database ga qo'shish
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            // Response qaytarish
            var response = new ProductResponseModel
            {
                Id = product.Id,
                Name = product.Name,
                Category_Id = product.CategoryId,
                Buy_Price = product.Buy_Price,
                Sell_Price = product.Sell_Price,
                Stock_Quantity = product.Stock_Quantity,
                Unit = product.Unit,
                Created_At = product.Created_At,
                Updated_At = product.Updated_At
            };

            return ApiResult<ProductResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            return ApiResult<ProductResponseModel>.Failure(
                new[] { $"Mahsulot yaratishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Mahsulotni yangilash
    /// </summary>
    public async Task<ApiResult<ProductResponseModel>> UpdateProductAsync(int id, ProductUpdateModel model)
    {
        try
        {
            // ID bo'yicha mahsulotni topish
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return ApiResult<ProductResponseModel>.Failure(
                    new[] { "Mahsulot topilmadi" });
            }

            // Kategoriya mavjudligini tekshirish
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == model.Category_Id);

            if (!categoryExists)
            {
                return ApiResult<ProductResponseModel>.Failure(
                    new[] { "Kategoriya topilmadi. Iltimos, mavjud kategoriyani tanlang" });
            }

            // Boshqa mahsulotda xuddi shu nom mavjudmi tekshirish
            var duplicateName = await _context.Products
                .AnyAsync(p => p.Name == model.Name && p.Id != id);

            if (duplicateName)
            {
                return ApiResult<ProductResponseModel>.Failure(
                    new[] { "Bu nomdagi mahsulot allaqachon mavjud" });
            }

            // Mahsulot ma'lumotlarini yangilash
            product.Name = model.Name;
            product.CategoryId = model.Category_Id;
            product.Buy_Price = model.Buy_Price;
            product.Sell_Price = model.Sell_Price;
            product.Stock_Quantity = model.Stock_Quantity;
            product.Unit = model.Unit;
            product.Updated_At = DateTime.UtcNow;

            // Database ga saqlash
            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            // Response qaytarish
            var response = new ProductResponseModel
            {
                Id = product.Id,
                Name = product.Name,
                Category_Id = product.CategoryId,
                Buy_Price = product.Buy_Price,
                Sell_Price = product.Sell_Price,
                Stock_Quantity = product.Stock_Quantity,
                Unit = product.Unit,
                Created_At = product.Created_At,
                Updated_At = product.Updated_At
            };

            return ApiResult<ProductResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            return ApiResult<ProductResponseModel>.Failure(
                new[] { $"Mahsulotni yangilashda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Mahsulotni o'chirish
    /// </summary>
    public async Task<ApiResult<bool>> DeleteProductAsync(int id)
    {
        try
        {
            // ID bo'yicha mahsulotni topish
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return ApiResult<bool>.Failure(
                    new[] { "Mahsulot topilmadi" });
            }

            // Mahsulotni o'chirish
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return ApiResult<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return ApiResult<bool>.Failure(
                new[] { $"Mahsulotni o'chirishda xatolik: {ex.Message}" });
        }
    }
}
