using Application.Models;
using Application.Models.Reports;

namespace Application.Services;

/// <summary>
/// Hisobotlar bilan ishlash uchun servis interfeysi
/// </summary>
public interface IReportService
{
    /// <summary>
    /// Oylik umumiy hisobot olish
    /// </summary>
    /// <param name="year">Yil</param>
    /// <param name="month">Oy (1-12)</param>
    /// <returns>Oylik hisobot ma'lumotlari</returns>
    Task<ApiResult<MonthlyReportModel>> GetMonthlyReportAsync(int year, int month);

    /// <summary>
    /// Eng ko'p sotilgan mahsulotlar ro'yxatini olish
    /// </summary>
    /// <param name="year">Yil</param>
    /// <param name="month">Oy (1-12)</param>
    /// <param name="limit">Nechta mahsulot qaytarish kerak (default: 10)</param>
    /// <returns>Eng ko'p sotilgan mahsulotlar ro'yxati</returns>
    Task<ApiResult<List<TopProductModel>>> GetTopProductsAsync(int year, int month, int limit = 10);

    /// <summary>
    /// Mijoz bo'yicha oylik sotuv xulosasini olish
    /// </summary>
    /// <param name="customerId">Xaridor ID raqami</param>
    /// <param name="year">Yil</param>
    /// <param name="month">Oy (1-12)</param>
    /// <returns>Mijoz bo'yicha oylik xulosa</returns>
    Task<ApiResult<CustomerSummaryModel>> GetCustomerSummaryAsync(int customerId, int year, int month);

    /// <summary>
    /// Barcha mahsulotlar bo'yicha stok va oylik sotuvlar hisobotini olish
    /// </summary>
    /// <param name="year">Yil</param>
    /// <param name="month">Oy (1-12)</param>
    /// <returns>Mahsulotlar bo'yicha stok va sotuvlar ma'lumotlari</returns>
    Task<ApiResult<List<ProductStockSalesModel>>> GetProductStockSalesReportAsync(int year, int month);
}
