using Application.Models;
using Application.Models.Sale;
using Core.Entities;
using DataAccess.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.Impl;

/// <summary>
/// Sotuv operatsiyalarini bajaruvchi servis
/// </summary>
public class SaleService : ISaleService
{
    private readonly DatabaseContext _context;

    public SaleService(DatabaseContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Yangi sotuv yaratish va ombordagi mahsulot miqdorini kamaytirish
    /// </summary>
    public async Task<ApiResult<SaleCreateResponseModel>> CreateSaleAsync(SaleCreateModel model)
    {
        // Transaction ichida ishlaymiz, chunki bir nechta operatsiyani bajaramiz
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // 1. Sotuvchi mavjudligini tekshirish
            var seller = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == model.User_Id);

            if (seller == null)
            {
                return ApiResult<SaleCreateResponseModel>.Failure(
                    new[] { "Sotuvchi topilmadi" });
            }

            // 2. Agar xaridor berilgan bo'lsa, uni tekshirish
            Customer? customer = null;
            if (model.Customer_Id.HasValue)
            {
                customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.Id == model.Customer_Id.Value);

                if (customer == null)
                {
                    return ApiResult<SaleCreateResponseModel>.Failure(
                        new[] { "Xaridor topilmadi" });
                }
            }

            // 3. Umumiy summani hisoblash va mahsulotlarni tekshirish
            decimal totalAmount = 0;
            var saleItems = new List<Sale_Item>();

            // Har bir mahsulot bo'yicha tekshirish va hisoblash
            foreach (var item in model.Items)
            {
                // Mahsulot mavjudligini tekshirish
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == item.Product_Id);

                if (product == null)
                {
                    await transaction.RollbackAsync();
                    return ApiResult<SaleCreateResponseModel>.Failure(
                        new[] { $"Mahsulot ID {item.Product_Id} topilmadi" });
                }

                // Omborda yetarli mahsulot borligini tekshirish
                if (product.Stock_Quantity < item.Quantity)
                {
                    await transaction.RollbackAsync();
                    return ApiResult<SaleCreateResponseModel>.Failure(
                        new[] { $"Mahsulot '{product.Name}' omborda yetarli emas. Mavjud: {product.Stock_Quantity}, Kerak: {item.Quantity}" });
                }

                // Narxni aniqlash (agar berilmagan bo'lsa, mahsulotdan olish)
                decimal unitPrice = item.Unit_Price ?? product.Sell_Price;

                if (unitPrice <= 0)
                {
                    await transaction.RollbackAsync();
                    return ApiResult<SaleCreateResponseModel>.Failure(
                        new[] { $"Mahsulot '{product.Name}' narxi noto'g'ri" });
                }

                // Har bir mahsulot uchun jami narxni hisoblash
                decimal totalPrice = item.Quantity * unitPrice;
                totalAmount += totalPrice;

                // Sale_Item obyektini yaratish
                saleItems.Add(new Sale_Item
                {
                    ProductId = item.Product_Id,
                    Quantity = item.Quantity,
                    Unit_Price = unitPrice,
                    Total_Price = totalPrice
                });

                // Mahsulotning stock_quantity sini kamaytirish
                product.Stock_Quantity -= item.Quantity;
                product.Updated_At = DateTime.UtcNow;
            }

            // 4. Qarz summasini hisoblash
            decimal debtAmount = totalAmount - model.Paid_Amount;

            // Agar to'lov jami summasidan katta bo'lsa, xatolik qaytarish
            if (debtAmount < 0)
            {
                await transaction.RollbackAsync();
                return ApiResult<SaleCreateResponseModel>.Failure(
                    new[] { "To'langan summa jami summadan katta bo'lishi mumkin emas" });
            }

            // 5. Sale yaratish
            var sale = new Core.Entities.Sale
            {
                UserId = model.User_Id,
                CustomerId = model.Customer_Id ?? 0,
                Total_Amount = totalAmount,
                Paid_Amount = model.Paid_Amount,
                Debt_Amount = debtAmount,
                Payment_Method = model.Payment_Method,
                Note = model.Note ?? string.Empty,
                Sale_Date = DateTime.UtcNow
            };

            await _context.Sales.AddAsync(sale);
            await _context.SaveChangesAsync();

            // 6. Sale_Items ni yaratish
            foreach (var saleItem in saleItems)
            {
                saleItem.SaleId = sale.Id;
                await _context.Sale_Items.AddAsync(saleItem);
            }

            // 7. Agar qarz qolgan bo'lsa va xaridor bo'lsa, xaridorning umumiy qarzini oshirish
            if (debtAmount > 0 && customer != null)
            {
                customer.Total_Debt += debtAmount;
            }

            // 8. O'zgarishlarni saqlash
            await _context.SaveChangesAsync();

            // 9. Transaction ni tasdiqlash
            await transaction.CommitAsync();

            // 10. Response qaytarish
            var response = new SaleCreateResponseModel
            {
                SaleId = sale.Id,
                Total_Amount = totalAmount,
                Paid_Amount = model.Paid_Amount,
                Debt_Amount = debtAmount,
                Sale_Date = sale.Sale_Date,
                Message = debtAmount > 0
                    ? $"Ogohlantirish: {debtAmount:N2} so'm qarz qoldi"
                    : "Sotuv muvaffaqiyatli yaratildi"
            };

            return ApiResult<SaleCreateResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            // Xatolik yuz bersa, transaction ni bekor qilamiz
            await transaction.RollbackAsync();
            return ApiResult<SaleCreateResponseModel>.Failure(
                new[] { $"Sotuv yaratishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Barcha sotuvlar ro'yxatini olish (filter bilan)
    /// </summary>
    public async Task<ApiResult<List<SaleResponseModel>>> GetAllSalesAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        int? customerId = null)
    {
        try
        {
            // Sotuvlarni database dan olish
            var query = _context.Sales
                .Include(s => s.User)
                .Include(s => s.Customer)
                .AsQueryable();

            // Filtrlarni qo'llash
            if (startDate.HasValue)
            {
                // Sanani UTC ga o'zgartirish
                var startDateUtc = startDate.Value.ToUniversalTime();
                query = query.Where(s => s.Sale_Date >= startDateUtc);
            }

            if (endDate.HasValue)
            {
                // Sanani UTC ga o'zgartirish va kun oxirigacha qo'shish
                var endDateUtc = endDate.Value.ToUniversalTime().AddDays(1).AddTicks(-1);
                query = query.Where(s => s.Sale_Date <= endDateUtc);
            }

            if (customerId.HasValue)
            {
                query = query.Where(s => s.CustomerId == customerId.Value);
            }

            // Sotuvlarni olish
            var sales = await query
                .OrderByDescending(s => s.Sale_Date)
                .ToListAsync();

            // Agar sotuvlar bo'lmasa
            if (!sales.Any())
            {
                return ApiResult<List<SaleResponseModel>>.Success(new List<SaleResponseModel>());
            }

            // Sale_Items ni alohida so'rov bilan olish
            var saleIds = sales.Select(s => s.Id).ToList();
            var saleItems = await _context.Sale_Items
                .Include(si => si.Product)
                .Where(si => saleIds.Contains(si.SaleId))
                .ToListAsync();

            // Sale entitylarini response modelga mapping qilish
            var saleResponseList = sales.Select(s => new SaleResponseModel
            {
                Id = s.Id,
                User_Id = s.UserId,
                SellerName = s.User?.Name ?? "Noma'lum",
                Customer_Id = s.CustomerId == 0 ? null : s.CustomerId,
                CustomerName = s.Customer?.Name,
                Total_Amount = s.Total_Amount,
                Paid_Amount = s.Paid_Amount,
                Debt_Amount = s.Debt_Amount,
                Payment_Method = s.Payment_Method,
                Note = s.Note,
                Sale_Date = s.Sale_Date,
                Items = saleItems
                    .Where(si => si.SaleId == s.Id)
                    .Select(si => new SaleItemResponseModel
                    {
                        Id = si.Id,
                        Product_Id = si.ProductId,
                        ProductName = si.Product?.Name ?? "Noma'lum",
                        Quantity = si.Quantity,
                        Unit_Price = si.Unit_Price,
                        Total_Price = si.Total_Price
                    }).ToList()
            }).ToList();

            return ApiResult<List<SaleResponseModel>>.Success(saleResponseList);
        }
        catch (Exception ex)
        {
            return ApiResult<List<SaleResponseModel>>.Failure(
                new[] { $"Sotuvlarni olishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// ID bo'yicha bitta sotuvni olish
    /// </summary>
    public async Task<ApiResult<SaleResponseModel>> GetSaleByIdAsync(int saleId)
    {
        try
        {
            // ID bo'yicha sotuvni database dan topish
            var sale = await _context.Sales
                .Include(s => s.User)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.Id == saleId);

            if (sale == null)
            {
                return ApiResult<SaleResponseModel>.Failure(
                    new[] { "Sotuv topilmadi" });
            }

            // Sale_Items ni olish
            var saleItems = await _context.Sale_Items
                .Include(si => si.Product)
                .Where(si => si.SaleId == saleId)
                .ToListAsync();

            // Sale entityni SaleResponseModel ga mapping qilish
            var saleResponse = new SaleResponseModel
            {
                Id = sale.Id,
                User_Id = sale.UserId,
                SellerName = sale.User?.Name ?? "Noma'lum",
                Customer_Id = sale.CustomerId == 0 ? null : sale.CustomerId,
                CustomerName = sale.Customer?.Name,
                Total_Amount = sale.Total_Amount,
                Paid_Amount = sale.Paid_Amount,
                Debt_Amount = sale.Debt_Amount,
                Payment_Method = sale.Payment_Method,
                Note = sale.Note,
                Sale_Date = sale.Sale_Date,
                Items = saleItems.Select(si => new SaleItemResponseModel
                {
                    Id = si.Id,
                    Product_Id = si.ProductId,
                    ProductName = si.Product?.Name ?? "Noma'lum",
                    Quantity = si.Quantity,
                    Unit_Price = si.Unit_Price,
                    Total_Price = si.Total_Price
                }).ToList()
            };

            return ApiResult<SaleResponseModel>.Success(saleResponse);
        }
        catch (Exception ex)
        {
            return ApiResult<SaleResponseModel>.Failure(
                new[] { $"Sotuvni olishda xatolik: {ex.Message}" });
        }
    }
}
