using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Hisobotlar bilan ishlash uchun API Controller
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Authorize] // Faqat autentifikatsiya qilingan foydalanuvchilar kirishi mumkin
public class ReportController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportController(IReportService reportService)
    {
        _reportService = reportService;
    }

    /// <summary>
    /// Oylik umumiy hisobot olish
    /// GET /api/reports/monthly?year=2025&month=1
    /// </summary>
    /// <param name="year">Yil (masalan: 2025)</param>
    /// <param name="month">Oy (1-12)</param>
    /// <returns>Oylik hisobot ma'lumotlari</returns>
    [HttpGet("monthly")]
    public async Task<IActionResult> GetMonthlyReport([FromQuery] int year, [FromQuery] int month)
    {
        // Yil va oy validatsiyasi
        if (year < 2000 || year > 2100)
        {
            return BadRequest(new { message = "Yil 2000 va 2100 orasida bo'lishi kerak" });
        }

        if (month < 1 || month > 12)
        {
            return BadRequest(new { message = "Oy 1 va 12 orasida bo'lishi kerak" });
        }

        var result = await _reportService.GetMonthlyReportAsync(year, month);

        if (result.Succeeded)
        {
            return Ok(result);
        }

        return BadRequest(result);
    }

    /// <summary>
    /// Eng ko'p sotilgan mahsulotlar ro'yxatini olish
    /// GET /api/reports/top-products?year=2025&month=1&limit=10
    /// </summary>
    /// <param name="year">Yil (masalan: 2025)</param>
    /// <param name="month">Oy (1-12)</param>
    /// <param name="limit">Nechta mahsulot qaytarish kerak (default: 10)</param>
    /// <returns>Eng ko'p sotilgan mahsulotlar ro'yxati</returns>
    [HttpGet("top-products")]
    public async Task<IActionResult> GetTopProducts(
        [FromQuery] int year,
        [FromQuery] int month,
        [FromQuery] int limit = 10)
    {
        // Yil va oy validatsiyasi
        if (year < 2000 || year > 2100)
        {
            return BadRequest(new { message = "Yil 2000 va 2100 orasida bo'lishi kerak" });
        }

        if (month < 1 || month > 12)
        {
            return BadRequest(new { message = "Oy 1 va 12 orasida bo'lishi kerak" });
        }

        // Limit validatsiyasi
        if (limit < 1 || limit > 100)
        {
            return BadRequest(new { message = "Limit 1 va 100 orasida bo'lishi kerak" });
        }

        var result = await _reportService.GetTopProductsAsync(year, month, limit);

        if (result.Succeeded)
        {
            return Ok(result);
        }

        return BadRequest(result);
    }

    /// <summary>
    /// Mijoz bo'yicha oylik sotuv xulosasini olish
    /// GET /api/reports/customer-summary?customer_id=1&year=2025&month=1
    /// </summary>
    /// <param name="customer_id">Xaridor ID raqami</param>
    /// <param name="year">Yil (masalan: 2025)</param>
    /// <param name="month">Oy (1-12)</param>
    /// <returns>Mijoz bo'yicha oylik xulosa</returns>
    [HttpGet("customer-summary")]
    public async Task<IActionResult> GetCustomerSummary(
        [FromQuery] int customer_id,
        [FromQuery] int year,
        [FromQuery] int month)
    {
        // Customer ID validatsiyasi
        if (customer_id < 1)
        {
            return BadRequest(new { message = "Xaridor ID noto'g'ri" });
        }

        // Yil va oy validatsiyasi
        if (year < 2000 || year > 2100)
        {
            return BadRequest(new { message = "Yil 2000 va 2100 orasida bo'lishi kerak" });
        }

        if (month < 1 || month > 12)
        {
            return BadRequest(new { message = "Oy 1 va 12 orasida bo'lishi kerak" });
        }

        var result = await _reportService.GetCustomerSummaryAsync(customer_id, year, month);

        if (result.Succeeded)
        {
            return Ok(result);
        }

        return BadRequest(result);
    }

    /// <summary>
    /// Barcha mahsulotlar bo'yicha stok va oylik sotuvlar hisobotini olish
    /// GET /api/reports/product-stock-sales?year=2025&month=1
    /// </summary>
    /// <param name="year">Yil (masalan: 2025)</param>
    /// <param name="month">Oy (1-12)</param>
    /// <returns>Mahsulotlar bo'yicha stok va sotuvlar ma'lumotlari</returns>
    [HttpGet("product-stock-sales")]
    public async Task<IActionResult> GetProductStockSales(
        [FromQuery] int year,
        [FromQuery] int month)
    {
        // Yil va oy validatsiyasi
        if (year < 2000 || year > 2100)
        {
            return BadRequest(new { message = "Yil 2000 va 2100 orasida bo'lishi kerak" });
        }

        if (month < 1 || month > 12)
        {
            return BadRequest(new { message = "Oy 1 va 12 orasida bo'lishi kerak" });
        }

        var result = await _reportService.GetProductStockSalesReportAsync(year, month);

        if (result.Succeeded)
        {
            return Ok(result);
        }

        return BadRequest(result);
    }
}
