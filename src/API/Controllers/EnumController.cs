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

    // Barcha o'lchov birliklarini olish 
    [HttpGet("units")]
    [AllowAnonymous]
    public IActionResult GetUnits()
    {
        var result = _enumService.GetUnits();

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    // Barcha foydalanuvchi rollarini olish 
    [HttpGet("roles")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetRoles()
    {
        var result = _enumService.GetRoles();

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    // Barcha to'lov usullarini olish 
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
