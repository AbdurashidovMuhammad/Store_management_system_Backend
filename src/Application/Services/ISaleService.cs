using Application.Models;
using Application.Models.Sale;

namespace Application.Services;

/// <summary>
/// Sotuv operatsiyalari uchun servis interface
/// </summary>
public interface ISaleService
{
    // Yangi sotuv yaratish
    Task<ApiResult<SaleCreateResponseModel>> CreateSaleAsync(SaleCreateModel model);

    // Barcha sotuvlar ro'yxatini olish
    Task<ApiResult<List<SaleResponseModel>>> GetAllSalesAsync(DateTime? startDate = null, DateTime? endDate = null, int? customerId = null);

    // ID bo'yicha bitta sotuvni olish
    Task<ApiResult<SaleResponseModel>> GetSaleByIdAsync(int saleId);
}
