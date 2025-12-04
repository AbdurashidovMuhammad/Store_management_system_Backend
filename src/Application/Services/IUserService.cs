using Application.Models;
using Application.Models.Users;
using Core.Enums;

namespace Application.Services;

/// <summary>
/// User bilan bog'liq operatsiyalar uchun interface
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Admin yaratish
    /// </summary>
    Task<ApiResult<UserCreateResponseModel>> RegisterAdminAsync(UserCreateModel model);

    /// <summary>
    /// Manager yaratish
    /// </summary>
    Task<ApiResult<UserCreateResponseModel>> RegisterManagerAsync(UserCreateModel model);

    /// <summary>
    /// Cashier yaratish
    /// </summary>
    Task<ApiResult<UserCreateResponseModel>> RegisterCashierAsync(UserCreateModel model);

    /// <summary>
    /// Login qilish (barcha rollar uchun)
    /// </summary>
    Task<ApiResult<UserLoginResponseModel>> LoginAsync(UserLoginModel model);

    /// <summary>
    /// Rol bo'yicha userlarni olish
    /// </summary>
    Task<ApiResult<List<UserResponseModel>>> GetUsersByRoleAsync(Role role);

    /// <summary>
    /// User ID bo'yicha userni olish
    /// </summary>
    Task<ApiResult<UserGetModel>> GetUserByIdAsync(int userId);
}
