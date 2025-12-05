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

    // Admin yaratish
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

    // Manager yaratish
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

    // Cashier yaratish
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

    // Login qilish (barcha rollar uchun)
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

    // User ID bo'yicha userni olish
    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetUserById([FromRoute] int id)
    {
        var result = await _userService.GetUserByIdAsync(id);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    // Barcha customerlarni olish
    [HttpGet("customers")]
    [Authorize]
    public async Task<IActionResult> GetAllCustomers()
    {
        var result = await _userService.GetAllCustomersAsync();

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }
}
