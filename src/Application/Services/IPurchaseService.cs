using Application.Models;
using Application.Models.Purchase;

namespace Application.Services;

/// <summary>
/// Xarid (omborga mahsulot qo'shish) bilan bog'liq operatsiyalar uchun interface
/// </summary>
public interface IPurchaseService
{
    // Yangi xarid yaratish va ombordagi mahsulot miqdorini oshirish
    Task<ApiResult<PurchaseCreateResponseModel>> CreatePurchaseAsync(PurchaseCreateModel model);

    // Barcha xaridlar ro'yxatini olish
    Task<ApiResult<List<PurchaseResponseModel>>> GetAllPurchasesAsync();

    // ID bo'yicha bitta xaridni olish
    Task<ApiResult<PurchaseResponseModel>> GetPurchaseByIdAsync(int purchaseId);
}
