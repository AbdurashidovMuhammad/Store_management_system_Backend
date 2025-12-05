using Application.Models.Purchase;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Xarid bilan bog'liq API endpointlar
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PurchaseController : ControllerBase
{
    private readonly IPurchaseService _purchaseService;

    public PurchaseController(IPurchaseService purchaseService)
    {
        _purchaseService = purchaseService;
    }

    // Yangi xarid yaratish 
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> CreatePurchase([FromBody] PurchaseCreateModel model)
    {
        // Validatsiya tekshiruvi
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Xarid yaratish
        var result = await _purchaseService.CreatePurchaseAsync(model);

        // Natijani tekshirish
        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    // Barcha xaridlar ro'yxatini olish
    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAllPurchases()
    {
        var result = await _purchaseService.GetAllPurchasesAsync();

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    // ID bo'yicha bitta xaridni olish
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetPurchaseById([FromRoute] int id)
    {
        var result = await _purchaseService.GetPurchaseByIdAsync(id);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }
}
