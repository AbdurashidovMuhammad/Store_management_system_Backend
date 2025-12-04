using Application.Helpers.GenerateJwt;
using Application.Models.Users;
using Application.Services;
using Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// User bilan bog'liq API endpointlar
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Admin yaratish
    /// </summary>
    /// <param name="model">Admin ma'lumotlari</param>
    /// <returns>Yaratilgan admin ning ID si</returns>
    [HttpPost("register/admin")]
    public async Task<IActionResult> RegisterAdmin([FromBody] UserCreateModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _userService.RegisterAdminAsync(model);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Manager yaratish
    /// </summary>
    /// <param name="model">Manager ma'lumotlari</param>
    /// <returns>Yaratilgan manager ning ID si</returns>
    [HttpPost("register/manager")]
    public async Task<IActionResult> RegisterManager([FromBody] UserCreateModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _userService.RegisterManagerAsync(model);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Cashier yaratish
    /// </summary>
    /// <param name="model">Cashier ma'lumotlari</param>
    /// <returns>Yaratilgan cashier ning ID si</returns>
    [HttpPost("register/cashier")]
    public async Task<IActionResult> RegisterCashier([FromBody] UserCreateModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _userService.RegisterCashierAsync(model);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Login qilish (barcha rollar uchun)
    /// </summary>
    /// <param name="model">Login ma'lumotlari (email va parol)</param>
    /// <returns>Access token va Refresh token</returns>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _userService.LoginAsync(model);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Rol bo'yicha userlarni olish (Faqat Admin)
    /// </summary>
    /// <param name="role">User roli (1=Admin, 2=Manager, 3=Cashier)</param>
    /// <returns>Tanlangan roldagi userlar ro'yxati</returns>
    [HttpGet("by-role/{role}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetUsersByRole([FromRoute] Role role)
    {
        var result = await _userService.GetUsersByRoleAsync(role);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// User ID bo'yicha userni olish
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>User ma'lumotlari</returns>
    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetUserById([FromRoute] int id)
    {
        var result = await _userService.GetUserByIdAsync(id);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }
}
