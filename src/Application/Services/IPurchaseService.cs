using Application.Models;
using Application.Models.Purchase;

namespace Application.Services;

/// <summary>
/// Xarid (omborga mahsulot qo'shish) bilan bog'liq operatsiyalar uchun interface
/// </summary>
public interface IPurchaseService
{
    /// <summary>
    /// Yangi xarid yaratish va ombordagi mahsulot miqdorini oshirish
    /// </summary>
    Task<ApiResult<PurchaseCreateResponseModel>> CreatePurchaseAsync(PurchaseCreateModel model);

    /// <summary>
    /// Barcha xaridlar ro'yxatini olish
    /// </summary>
    Task<ApiResult<List<PurchaseResponseModel>>> GetAllPurchasesAsync();

    /// <summary>
    /// ID bo'yicha bitta xaridni olish
    /// </summary>
    Task<ApiResult<PurchaseResponseModel>> GetPurchaseByIdAsync(int purchaseId);
}
