using Application.Models;
using Application.Models.Purchase;
using Core.Entities;
using DataAccess.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.Impl;

/// <summary>
/// Xarid (omborga mahsulot qo'shish) bilan bog'liq operatsiyalarni bajaruvchi servis
/// </summary>
public class PurchaseService : IPurchaseService
{
    private readonly DatabaseContext _context;

    public PurchaseService(DatabaseContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Yangi xarid yaratish va ombordagi mahsulot miqdorini oshirish
    /// </summary>
    public async Task<ApiResult<PurchaseCreateResponseModel>> CreatePurchaseAsync(PurchaseCreateModel model)
    {
        // Transaction ichida ishlaymiz, chunki bir nechta operatsiyani bajaramiz
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // 1. Supplier mavjudligini tekshirish
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.Id == model.Supplier_Id);

            if (supplier == null)
            {
                return ApiResult<PurchaseCreateResponseModel>.Failure(
                    new[] { "Yetkazib beruvchi topilmadi" });
            }

            // 2. Umumiy summani hisoblash
            decimal totalCost = 0;
            foreach (var item in model.Items)
            {
                totalCost += item.Quantity * item.Buy_Price;
            }

            // 3. Purchase yaratish
            var purchase = new Purchase
            {
                SupplierId = model.Supplier_Id,
                Total_Cost = totalCost,
                Purchase_Date = DateTime.UtcNow
            };

            await _context.Purchases.AddAsync(purchase);
            await _context.SaveChangesAsync();

            // 4. Har bir mahsulot uchun Purchase_Item yaratish va stock_quantity ni oshirish
            foreach (var item in model.Items)
            {
                // Mahsulot mavjudligini tekshirish
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == item.Product_Id);

                if (product == null)
                {
                    // Agar mahsulot topilmasa, transaction ni bekor qilamiz
                    await transaction.RollbackAsync();
                    return ApiResult<PurchaseCreateResponseModel>.Failure(
                        new[] { $"Mahsulot ID {item.Product_Id} topilmadi" });
                }

                // Purchase_Item yaratish
                var purchaseItem = new Purchase_Item
                {
                    PurchaseId = purchase.Id,
                    ProductId = item.Product_Id,
                    Quantity = item.Quantity,
                    Buy_Price = item.Buy_Price
                };

                await _context.Purchase_Items.AddAsync(purchaseItem);

                // Mahsulotning stock_quantity sini oshirish
                product.Stock_Quantity += item.Quantity;
                product.Updated_At = DateTime.UtcNow;
            }

            // 5. O'zgarishlarni saqlash
            await _context.SaveChangesAsync();

            // 6. Transaction ni tasdiqlash
            await transaction.CommitAsync();

            // 7. Response qaytarish
            var response = new PurchaseCreateResponseModel
            {
                PurchaseId = purchase.Id,
                TotalCost = totalCost,
                PurchaseDate = purchase.Purchase_Date
            };

            return ApiResult<PurchaseCreateResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            // Xatolik yuz bersa, transaction ni bekor qilamiz
            await transaction.RollbackAsync();
            return ApiResult<PurchaseCreateResponseModel>.Failure(
                new[] { $"Xarid yaratishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Barcha xaridlar ro'yxatini olish
    /// </summary>
    public async Task<ApiResult<List<PurchaseResponseModel>>> GetAllPurchasesAsync()
    {
        try
        {
            // Barcha xaridlarni database dan olish (Supplier va Purchase_Items bilan birga)
            var purchases = await _context.Purchases
                .Include(p => p.Supplier)
                .Include(p => p.Purchase_Items)
                    .ThenInclude(pi => pi.Product)
                .OrderByDescending(p => p.Purchase_Date)
                .ToListAsync();

            // Agar xaridlar bo'lmasa
            if (!purchases.Any())
            {
                return ApiResult<List<PurchaseResponseModel>>.Success(new List<PurchaseResponseModel>());
            }

            // Purchase entitylarini response modelga mapping qilish
            var purchaseResponseList = purchases.Select(p => new PurchaseResponseModel
            {
                Id = p.Id,
                Supplier_Id = p.SupplierId,
                SupplierName = p.Supplier?.Name ?? "Noma'lum",
                Total_Cost = p.Total_Cost,
                Purchase_Date = p.Purchase_Date,
                Items = p.Purchase_Items?.Select(pi => new PurchaseItemResponseModel
                {
                    Id = pi.Id,
                    Product_Id = pi.ProductId,
                    ProductName = pi.Product?.Name ?? "Noma'lum",
                    Quantity = pi.Quantity,
                    Buy_Price = pi.Buy_Price,
                    SubTotal = pi.Quantity * pi.Buy_Price
                }).ToList() ?? new List<PurchaseItemResponseModel>()
            }).ToList();

            return ApiResult<List<PurchaseResponseModel>>.Success(purchaseResponseList);
        }
        catch (Exception ex)
        {
            return ApiResult<List<PurchaseResponseModel>>.Failure(
                new[] { $"Xaridlarni olishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// ID bo'yicha bitta xaridni olish
    /// </summary>
    public async Task<ApiResult<PurchaseResponseModel>> GetPurchaseByIdAsync(int purchaseId)
    {
        try
        {
            // ID bo'yicha xaridni database dan topish (Supplier va Purchase_Items bilan birga)
            var purchase = await _context.Purchases
                .Include(p => p.Supplier)
                .Include(p => p.Purchase_Items)
                    .ThenInclude(pi => pi.Product)
                .FirstOrDefaultAsync(p => p.Id == purchaseId);

            if (purchase == null)
            {
                return ApiResult<PurchaseResponseModel>.Failure(
                    new[] { "Xarid topilmadi" });
            }

            // Purchase entityni PurchaseResponseModel ga mapping qilish
            var purchaseResponse = new PurchaseResponseModel
            {
                Id = purchase.Id,
                Supplier_Id = purchase.SupplierId,
                SupplierName = purchase.Supplier?.Name ?? "Noma'lum",
                Total_Cost = purchase.Total_Cost,
                Purchase_Date = purchase.Purchase_Date,
                Items = purchase.Purchase_Items?.Select(pi => new PurchaseItemResponseModel
                {
                    Id = pi.Id,
                    Product_Id = pi.ProductId,
                    ProductName = pi.Product?.Name ?? "Noma'lum",
                    Quantity = pi.Quantity,
                    Buy_Price = pi.Buy_Price,
                    SubTotal = pi.Quantity * pi.Buy_Price
                }).ToList() ?? new List<PurchaseItemResponseModel>()
            };

            return ApiResult<PurchaseResponseModel>.Success(purchaseResponse);
        }
        catch (Exception ex)
        {
            return ApiResult<PurchaseResponseModel>.Failure(
                new[] { $"Xaridni olishda xatolik: {ex.Message}" });
        }
    }
}
