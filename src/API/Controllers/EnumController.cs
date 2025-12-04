using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Enum qiymatlarini olish uchun API endpointlar
/// </summary>
[ApiController]
[Route("api/enums")]
public class EnumController : ControllerBase
{
    private readonly IEnumService _enumService;

    public EnumController(IEnumService enumService)
    {
        _enumService = enumService;
    }

    /// <summary>
    /// Barcha o'lchov birliklarini olish (Unit enum)
    /// GET /api/enums/units
    /// </summary>
    /// <returns>O'lchov birliklari ro'yxati</returns>
    [HttpGet("units")]
    [AllowAnonymous]
    public IActionResult GetUnits()
    {
        var result = _enumService.GetUnits();

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Barcha foydalanuvchi rollarini olish (Role enum)
    /// GET /api/enums/roles
    /// </summary>
    /// <returns>Rollar ro'yxati</returns>
    [HttpGet("roles")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetRoles()
    {
        var result = _enumService.GetRoles();

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Barcha to'lov usullarini olish (Payment_Method enum)
    /// GET /api/enums/payment-methods
    /// </summary>
    /// <returns>To'lov usullari ro'yxati</returns>
    [HttpGet("payment-methods")]
    [Authorize]
    public IActionResult GetPaymentMethods()
    {
        var result = _enumService.GetPaymentMethods();

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }
}
