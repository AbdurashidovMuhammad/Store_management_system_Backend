using Application.Models;
using Application.Models.Customers;
using Application.Models.Users;
using Core.Enums;

namespace Application.Services;

/// <summary>
/// User bilan bog'liq operatsiyalar uchun interface
/// </summary>
public interface IUserService
{
    // Admin yaratish
    Task<ApiResult<UserCreateResponseModel>> RegisterAdminAsync(UserCreateModel model);

    // Manager yaratish
    Task<ApiResult<UserCreateResponseModel>> RegisterManagerAsync(UserCreateModel model);

    // Cashier yaratish
    Task<ApiResult<UserCreateResponseModel>> RegisterCashierAsync(UserCreateModel model);

    // Login qilish (barcha rollar uchun)
    Task<ApiResult<UserLoginResponseModel>> LoginAsync(UserLoginModel model);

    // Rol bo'yicha userlarni olish
    Task<ApiResult<List<UserResponseModel>>> GetUsersByRoleAsync(Role role);

    // User ID bo'yicha userni olish
    Task<ApiResult<UserGetModel>> GetUserByIdAsync(int userId);

    // Barcha customerlarni olish
    Task<ApiResult<List<CustomerResponseModel>>> GetAllCustomersAsync();
}
