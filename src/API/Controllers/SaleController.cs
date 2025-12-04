using Application.Models.Sale;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Sotuv (mahsulot sotish) bilan bog'liq API endpointlar
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SaleController : ControllerBase
{
    private readonly ISaleService _saleService;

    public SaleController(ISaleService saleService)
    {
        _saleService = saleService;
    }

    /// <summary>
    /// Yangi sotuv yaratish
    /// </summary>
    /// <param name="model">Sotuv ma'lumotlari</param>
    /// <returns>Yaratilgan sotuv ma'lumotlari</returns>
    [HttpPost]
    public async Task<IActionResult> CreateSale([FromBody] SaleCreateModel model)
    {
        // Validatsiya tekshiruvi
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Sotuv yaratish
        var result = await _saleService.CreateSaleAsync(model);

        // Natijani tekshirish
        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Barcha sotuvlar ro'yxatini olish (filter bilan)
    /// </summary>
    /// <param name="startDate">Boshlanish sanasi (ixtiyoriy)</param>
    /// <param name="endDate">Tugash sanasi (ixtiyoriy)</param>
    /// <param name="customerId">Xaridor ID (ixtiyoriy)</param>
    /// <returns>Sotuvlar ro'yxati</returns>
    [HttpGet]
    public async Task<IActionResult> GetAllSales(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int? customerId = null)
    {
        // Sotuvlarni olish (filter bilan)
        var result = await _saleService.GetAllSalesAsync(startDate, endDate, customerId);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// ID bo'yicha bitta sotuvni olish
    /// </summary>
    /// <param name="id">Sotuv ID</param>
    /// <returns>Sotuv ma'lumotlari</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetSaleById([FromRoute] int id)
    {
        // ID bo'yicha sotuvni olish
        var result = await _saleService.GetSaleByIdAsync(id);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }
}
