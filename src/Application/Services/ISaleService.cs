using Application.Models;
using Application.Models.Sale;

namespace Application.Services;

/// <summary>
/// Sotuv operatsiyalari uchun servis interface
/// </summary>
public interface ISaleService
{
    /// <summary>
    /// Yangi sotuv yaratish
    /// </summary>
    Task<ApiResult<SaleCreateResponseModel>> CreateSaleAsync(SaleCreateModel model);

    /// <summary>
    /// Barcha sotuvlar ro'yxatini olish
    /// </summary>
    Task<ApiResult<List<SaleResponseModel>>> GetAllSalesAsync(DateTime? startDate = null, DateTime? endDate = null, int? customerId = null);

    /// <summary>
    /// ID bo'yicha bitta sotuvni olish
    /// </summary>
    Task<ApiResult<SaleResponseModel>> GetSaleByIdAsync(int saleId);
}
