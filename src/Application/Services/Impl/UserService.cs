using Application.Helpers.GenerateJwt;
using Application.Helpers.PasswordHashers;
using Application.Models;
using Application.Models.Customers;
using Application.Models.Users;
using Core.Entities;
using Core.Enums;
using DataAccess.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.Impl;

/// <summary>
/// User bilan bog'liq operatsiyalarni bajaruvchi servis
/// </summary>
public class UserService : IUserService
{
    private readonly DatabaseContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenHandler _jwtTokenHandler;

    public UserService(
        DatabaseContext context,
        IPasswordHasher passwordHasher,
        IJwtTokenHandler jwtTokenHandler)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtTokenHandler = jwtTokenHandler;
    }

    /// <summary>
    /// Admin yaratish
    /// </summary>
    public async Task<ApiResult<UserCreateResponseModel>> RegisterAdminAsync(UserCreateModel model)
    {
        return await RegisterUserAsync(model, Role.Admin);
    }

    /// <summary>
    /// Manager yaratish
    /// </summary>
    public async Task<ApiResult<UserCreateResponseModel>> RegisterManagerAsync(UserCreateModel model)
    {
        return await RegisterUserAsync(model, Role.Manager);
    }

    /// <summary>
    /// Cashier yaratish
    /// </summary>
    public async Task<ApiResult<UserCreateResponseModel>> RegisterCashierAsync(UserCreateModel model)
    {
        return await RegisterUserAsync(model, Role.Cashier);
    }

    /// <summary>
    /// Login qilish (barcha rollar uchun)
    /// </summary>
    public async Task<ApiResult<UserLoginResponseModel>> LoginAsync(UserLoginModel model)
    {
        try
        {
            // Debug: Kiruvchi ma'lumotlarni log qilamiz
            System.Diagnostics.Debug.WriteLine($"Login attempt - Email: {model.Email}");

            // Userni email bo'yicha topish (case-insensitive)
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.Equals(model.Email, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                System.Diagnostics.Debug.WriteLine($"User not found with email: {model.Email}");
                return ApiResult<UserLoginResponseModel>.Failure(
                    new[] { "Email yoki parol noto'g'ri" });
            }

            System.Diagnostics.Debug.WriteLine($"User found - ID: {user.Id}, Email: {user.Email}, Role: {user.Role}");

            // Parolni tekshirish
            var isPasswordValid = _passwordHasher.VerifyPassword(model.Password, user.Password_Hash);

            if (!isPasswordValid)
            {
                System.Diagnostics.Debug.WriteLine($"Password verification failed for user: {user.Email}");
                return ApiResult<UserLoginResponseModel>.Failure(
                    new[] { "Email yoki parol noto'g'ri" });
            }

            System.Diagnostics.Debug.WriteLine($"Password verified successfully for user: {user.Email}");

            // Agar user uchun Customer mavjud bo'lmasa, yaratish
            var existingCustomer = await _context.Customers
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (existingCustomer == null)
            {
                var customer = new Customer
                {
                    UserId = user.Id,
                    Total_Debt = 0
                };

                await _context.Customers.AddAsync(customer);
                await _context.SaveChangesAsync();
            }

            // Refresh token yaratish
            var refreshToken = _jwtTokenHandler.GenerateRefreshToken();

            // Access token yaratish 
            var accessToken = _jwtTokenHandler.GenerateAccessToken(user, refreshToken);

            // Response qaytarish
            var response = new UserLoginResponseModel
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };

            return ApiResult<UserLoginResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            return ApiResult<UserLoginResponseModel>.Failure(
                new[] { $"Login qilishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Rol bo'yicha userlarni olish
    /// </summary>
    public async Task<ApiResult<List<UserResponseModel>>> GetUsersByRoleAsync(Role role)
    {
        try
        {
            // Rol bo'yicha userlarni database dan olish
            var users = await _context.Users
                .Where(u => u.Role == role)
                .OrderByDescending(u => u.Created_At)
                .ToListAsync();

            // User entitylarini response modelga mapping qilish
            var userResponseList = users.Select(u => new UserResponseModel
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Role = u.Role,
                CreatedAt = u.Created_At,
                UpdatedAt = u.Updated_At
            }).ToList();

            return ApiResult<List<UserResponseModel>>.Success(userResponseList);
        }
        catch (Exception ex)
        {
            return ApiResult<List<UserResponseModel>>.Failure(
                new[] { $"Userlarni olishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// User ID bo'yicha userni olish
    /// </summary>
    public async Task<ApiResult<UserGetModel>> GetUserByIdAsync(int userId)
    {
        try
        {
            // User ID bo'yicha userni database dan topish
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return ApiResult<UserGetModel>.Failure(
                    new[] { "User topilmadi" });
            }

            // User entityni UserGetModel ga mapping qilish
            var userModel = new UserGetModel
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                CreatedAt = user.Created_At,
                UpdatedAt = user.Updated_At
            };

            return ApiResult<UserGetModel>.Success(userModel);
        }
        catch (Exception ex)
        {
            return ApiResult<UserGetModel>.Failure(
                new[] { $"Userni olishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Barcha customerlarni olish
    /// </summary>
    public async Task<ApiResult<List<CustomerResponseModel>>> GetAllCustomersAsync()
    {
        try
        {
            // Barcha customerlarni database dan olish
            var customers = await _context.Customers
                .Include(c => c.User)
                .OrderBy(c => c.Id)
                .ToListAsync();

            // Customer entitylarini response modelga mapping qilish
            var customerResponseList = customers.Select(c => new CustomerResponseModel
            {
                Id = c.Id,
                UserId = c.UserId,
                Name = c.Name ?? c.User?.Name, // Agar Customer Name bo'sh bo'lsa, User Name ni olish
                Phone = c.Phone,
                Address = c.Address,
                Total_Debt = c.Total_Debt
            }).ToList();

            return ApiResult<List<CustomerResponseModel>>.Success(customerResponseList);
        }
        catch (Exception ex)
        {
            return ApiResult<List<CustomerResponseModel>>.Failure(
                new[] { $"Customerlarni olishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Userni database ga saqlash (umumiy metod)
    /// </summary>
    private async Task<ApiResult<UserCreateResponseModel>> RegisterUserAsync(UserCreateModel model, Role role)
    {
        try
        {
            // Email avval ro'yxatdan o'tganmi tekshirish
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email);

            if (existingUser != null)
            {
                return ApiResult<UserCreateResponseModel>.Failure(
                    new[] { "Bu email allaqachon ro'yxatdan o'tgan" });
            }

            // Parolni heshlash
            var hashedPassword = _passwordHasher.HashPassword(model.Password);

            // Yangi user yaratish
            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                Password_Hash = hashedPassword,
                Role = role,
                Created_At = DateTime.UtcNow,
                Updated_At = DateTime.UtcNow
            };

            // Database ga qo'shish
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            // Har bir user uchun Customer yaratish
            var customer = new Customer
            {
                UserId = user.Id,
                Total_Debt = 0
            };

            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();

            // Response qaytarish
            var response = new UserCreateResponseModel
            {
                UserId = user.Id
            };

            return ApiResult<UserCreateResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            return ApiResult<UserCreateResponseModel>.Failure(
                new[] { $"User yaratishda xatolik: {ex.Message}" });
        }
    }
}
