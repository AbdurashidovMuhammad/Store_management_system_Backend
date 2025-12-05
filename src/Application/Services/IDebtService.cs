using Application.Models;
using Application.Models.Debts;

namespace Application.Services;

/// <summary>
/// Qarz va to'lovlarni boshqarish uchun servis interface
/// </summary>
public interface IDebtService
{
    // Mijoz qarzlarini olish
    Task<ApiResult<CustomerDebtResponseModel>> GetCustomerDebtsAsync(int customerId);

    // Mijoz qarziga to'lov qilish
    Task<ApiResult<PaymentResponseModel>> CreatePaymentAsync(int customerId, PaymentCreateModel model);

    // Barcha qarzdor mijozlar ro'yxatini olish
    Task<ApiResult<List<CustomerDebtResponseModel>>> GetAllDebtorsAsync();
}
