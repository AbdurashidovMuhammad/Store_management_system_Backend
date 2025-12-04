using Application.Models.Purchase;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Xarid (omborga mahsulot qo'shish) bilan bog'liq API endpointlar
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

    /// <summary>
    /// Yangi xarid yaratish (omborga mahsulot qo'shish)
    /// </summary>
    /// <param name="model">Xarid ma'lumotlari</param>
    /// <returns>Yaratilgan xarid ma'lumotlari</returns>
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

    /// <summary>
    /// Barcha xaridlar ro'yxatini olish
    /// </summary>
    /// <returns>Xaridlar ro'yxati</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAllPurchases()
    {
        var result = await _purchaseService.GetAllPurchasesAsync();

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// ID bo'yicha bitta xaridni olish
    /// </summary>
    /// <param name="id">Xarid ID</param>
    /// <returns>Xarid ma'lumotlari</returns>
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
