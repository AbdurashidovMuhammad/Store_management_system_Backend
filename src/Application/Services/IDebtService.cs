using Application.Models;
using Application.Models.Debts;

namespace Application.Services;

/// <summary>
/// Qarz va to'lovlarni boshqarish uchun servis interface
/// </summary>
public interface IDebtService
{
    /// <summary>
    /// Mijoz qarzlarini olish
    /// </summary>
    /// <param name="customerId">Mijoz IDsi</param>
    /// <returns>Mijozning qarz ma'lumotlari va tranzaksiyalar tarixi</returns>
    Task<ApiResult<CustomerDebtResponseModel>> GetCustomerDebtsAsync(int customerId);

    /// <summary>
    /// Mijoz qarziga to'lov qilish
    /// </summary>
    /// <param name="customerId">Mijoz IDsi</param>
    /// <param name="model">To'lov ma'lumotlari</param>
    /// <returns>To'lov natijasi</returns>
    Task<ApiResult<PaymentResponseModel>> CreatePaymentAsync(int customerId, PaymentCreateModel model);

    /// <summary>
    /// Barcha qarzdor mijozlar ro'yxatini olish
    /// </summary>
    /// <returns>Qarzdor mijozlar ro'yxati</returns>
    Task<ApiResult<List<CustomerDebtResponseModel>>> GetAllDebtorsAsync();
}
