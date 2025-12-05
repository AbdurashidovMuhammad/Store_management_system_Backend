using Application.Models;
using Application.Models.Reports;
using DataAccess.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.Impl;

/// <summary>
/// Hisobotlar bilan ishlash uchun servis implementatsiyasi
/// </summary>
public class ReportService : IReportService
{
    private readonly DatabaseContext _context;

    public ReportService(DatabaseContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Oylik umumiy hisobot olish
    /// Oydagi umumiy sotuvlar, daromadlar va xarajatlarni ko'rsatadi
    /// </summary>
    public async Task<ApiResult<MonthlyReportModel>> GetMonthlyReportAsync(int year, int month)
    {
        try
        {
            // Oy boshlanishi va oxiri sanalarini aniqlash (UTC)
            var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = startDate.AddMonths(1).AddTicks(-1);

            // Oydagi barcha sotuvlarni olish
            var sales = await _context.Sales
                .Where(s => s.Sale_Date >= startDate && s.Sale_Date <= endDate)
                .ToListAsync();

            // Oydagi barcha xaridlarni olish
            var purchases = await _context.Purchases
                .Where(p => p.Purchase_Date >= startDate && p.Purchase_Date <= endDate)
                .ToListAsync();

            // Oy davomida sotilgan jami mahsulotlar miqdori
            var saleIds = sales.Select(s => s.Id).ToList();
            decimal totalQuantitySold = await _context.Sale_Items
                .Where(si => saleIds.Contains(si.SaleId))
                .SumAsync(si => si.Quantity);

            // Oy davomida olingan jami daromad
            decimal totalRevenue = sales.Sum(s => s.Total_Amount);

            // Oy davomida qilingan jami xarajat
            decimal totalExpenses = purchases.Sum(p => p.Total_Cost);

            // Sof foyda = daromad - xarajat
            decimal netProfit = totalRevenue - totalExpenses;

            // Naqd to'lovlar va qarzlar
            decimal totalPaidAmount = sales.Sum(s => s.Paid_Amount);
            decimal totalDebtAmount = sales.Sum(s => s.Debt_Amount);

            // Bitta sotuvning o'rtacha summasi
            decimal averageSaleAmount = sales.Any() ? totalRevenue / sales.Count : 0;

            var report = new MonthlyReportModel
            {
                Year = year,
                Month = month,
                TotalQuantitySold = totalQuantitySold,
                TotalRevenue = totalRevenue,
                TotalExpenses = totalExpenses,
                NetProfit = netProfit,
                TotalSalesCount = sales.Count,
                TotalPaidAmount = totalPaidAmount,
                TotalDebtAmount = totalDebtAmount,
                AverageSaleAmount = averageSaleAmount
            };

            return ApiResult<MonthlyReportModel>.Success(report);
        }
        catch (Exception ex)
        {
            return ApiResult<MonthlyReportModel>.Failure(
                new[] { $"Oylik hisobot olishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Eng ko'p sotilgan mahsulotlar ro'yxatini olish
    /// Top N ta mahsulotni sotilgan miqdor bo'yicha tartiblab qaytaradi
    /// </summary>
    public async Task<ApiResult<List<TopProductModel>>> GetTopProductsAsync(int year, int month, int limit = 10)
    {
        try
        {
            // Oy boshlanishi va oxiri sanalarini aniqlash (UTC)
            var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = startDate.AddMonths(1).AddTicks(-1);

            // Mahsulotlarni guruhlash va eng ko'p sotiganlarini topish
            var topProducts = await _context.Sale_Items
                .Include(si => si.Sale)
                .Include(si => si.Product)
                    .ThenInclude(p => p.Category)
                .Where(si => si.Sale.Sale_Date >= startDate && si.Sale.Sale_Date <= endDate)
                .GroupBy(si => new
                {
                    ProductId = si.ProductId,
                    ProductName = si.Product.Name,
                    CategoryName = si.Product.Category.Name,
                    CurrentStock = si.Product.Stock_Quantity,
                    SellPrice = si.Product.Sell_Price
                })
                .Select(g => new TopProductModel
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.ProductName,
                    CategoryName = g.Key.CategoryName,
                    TotalQuantitySold = g.Sum(si => si.Quantity),
                    TotalRevenue = g.Sum(si => si.Total_Price),
                    SalesCount = g.Count(),
                    CurrentStock = g.Key.CurrentStock,
                    SellPrice = g.Key.SellPrice
                })
                .OrderByDescending(p => p.TotalQuantitySold)
                .Take(limit)
                .ToListAsync();

            return ApiResult<List<TopProductModel>>.Success(topProducts);
        }
        catch (Exception ex)
        {
            return ApiResult<List<TopProductModel>>.Failure(
                new[] { $"Eng ko'p sotilgan mahsulotlarni olishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Mijoz bo'yicha oylik sotuv xulosasini olish
    /// Konkret mijozning oydagi sotuvlari, to'lovlari va qarzlarini ko'rsatadi
    /// </summary>
    public async Task<ApiResult<CustomerSummaryModel>> GetCustomerSummaryAsync(int customerId, int year, int month)
    {
        try
        {
            // Mijoz mavjudligini tekshirish
            var customer = await _context.Customers
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == customerId);

            if (customer == null)
            {
                return ApiResult<CustomerSummaryModel>.Failure(
                    new[] { "Xaridor topilmadi" });
            }

            // Oy boshlanishi va oxiri sanalarini aniqlash (UTC)
            var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = startDate.AddMonths(1).AddTicks(-1);

            // Mijozning oydagi sotuvlarini olish
            var customerSales = await _context.Sales
                .Where(s => s.CustomerId == customerId &&
                           s.Sale_Date >= startDate &&
                           s.Sale_Date <= endDate)
                .ToListAsync();

            // Umumiy sotuvlar summasini hisoblash
            decimal totalSalesAmount = customerSales.Sum(s => s.Total_Amount);

            // To'langan summa
            decimal totalPaidAmount = customerSales.Sum(s => s.Paid_Amount);

            // Oydagi qarz summasi
            decimal monthlyDebtAmount = customerSales.Sum(s => s.Debt_Amount);

            // Oxirgi sotuv sanasini topish
            DateTime? lastSaleDate = customerSales.Any()
                ? customerSales.Max(s => s.Sale_Date)
                : null;

            var summary = new CustomerSummaryModel
            {
                CustomerId = customerId,
                CustomerName = customer.Name ?? customer.User?.Name ?? "Noma'lum",
                CustomerPhone = customer.Phone ?? string.Empty,
                TotalSalesAmount = totalSalesAmount,
                TotalPaidAmount = totalPaidAmount,
                MonthlyDebtAmount = monthlyDebtAmount,
                TotalDebt = customer.Total_Debt, // Jami qarz (oydagi + oldingi)
                SalesCount = customerSales.Count,
                LastSaleDate = lastSaleDate
            };

            return ApiResult<CustomerSummaryModel>.Success(summary);
        }
        catch (Exception ex)
        {
            return ApiResult<CustomerSummaryModel>.Failure(
                new[] { $"Mijoz xulosasini olishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Barcha mahsulotlar bo'yicha stok va oylik sotuvlar hisobotini olish
    /// Har bir mahsulotning joriy stoki va oydagi sotuvlarini ko'rsatadi
    /// </summary>
    public async Task<ApiResult<List<ProductStockSalesModel>>> GetProductStockSalesReportAsync(int year, int month)
    {
        try
        {
            // Oy boshlanishi va oxiri sanalarini aniqlash (UTC)
            var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = startDate.AddMonths(1).AddTicks(-1);

            // Barcha mahsulotlarni olish
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();

            // Oydagi sotuvlarni mahsulot bo'yicha guruhlash
            var monthlySales = await _context.Sale_Items
                .Include(si => si.Sale)
                .Where(si => si.Sale.Sale_Date >= startDate && si.Sale.Sale_Date <= endDate)
                .GroupBy(si => si.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    TotalQuantity = g.Sum(si => si.Quantity),
                    TotalRevenue = g.Sum(si => si.Total_Price)
                })
                .ToListAsync();

            // Har bir mahsulot uchun stok va sotuv ma'lumotlarini birlashtirish
            var report = products.Select(p =>
            {
                // Bu mahsulotning oylik sotuvini topish
                var sales = monthlySales.FirstOrDefault(ms => ms.ProductId == p.Id);
                decimal monthlySoldQuantity = sales?.TotalQuantity ?? 0;
                decimal monthlyRevenue = sales?.TotalRevenue ?? 0;

                // Har bir sotilgan mahsulotdan qancha foyda kelganini hisoblash
                decimal monthlyProfit = monthlySoldQuantity * (p.Sell_Price - p.Buy_Price);

                return new ProductStockSalesModel
                {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    CategoryName = p.Category?.Name ?? "Noma'lum",
                    CurrentStock = p.Stock_Quantity,
                    MonthlySoldQuantity = monthlySoldQuantity,
                    MonthlyRevenue = monthlyRevenue,
                    SellPrice = p.Sell_Price,
                    BuyPrice = p.Buy_Price,
                    MonthlyProfit = monthlyProfit
                };
            })
            .OrderByDescending(p => p.MonthlySoldQuantity)
            .ToList();

            return ApiResult<List<ProductStockSalesModel>>.Success(report);
        }
        catch (Exception ex)
        {
            return ApiResult<List<ProductStockSalesModel>>.Failure(
                new[] { $"Mahsulotlar hisobotini olishda xatolik: {ex.Message}" });
        }
    }
}
