using Application.Models.Debts;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Qarz va to'lovlarni boshqarish uchun API endpointlar
/// </summary>
[ApiController]
[Route("api/customers")]
[Authorize]
public class DebtController : ControllerBase
{
    private readonly IDebtService _debtService;

    public DebtController(IDebtService debtService)
    {
        _debtService = debtService;
    }

    /// <summary>
    /// Barcha qarzdor mijozlar ro'yxatini olish
    /// </summary>
    /// <returns>Qarzdor mijozlar ro'yxati</returns>
    [HttpGet("debtors")]
    public async Task<IActionResult> GetAllDebtors()
    {
        // Barcha qarzdor mijozlarni olish
        var result = await _debtService.GetAllDebtorsAsync();

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Bitta mijozning qarz ma'lumotlarini olish
    /// </summary>
    /// <param name="id">Mijoz ID</param>
    /// <returns>Mijozning qarz ma'lumotlari va tranzaksiyalar tarixi</returns>
    [HttpGet("{id}/debts")]
    public async Task<IActionResult> GetCustomerDebts([FromRoute] int id)
    {
        // Mijoz qarzlarini olish
        var result = await _debtService.GetCustomerDebtsAsync(id);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Mijoz qarziga to'lov kiritish
    /// </summary>
    /// <param name="id">Mijoz ID</param>
    /// <param name="model">To'lov ma'lumotlari</param>
    /// <returns>To'lov natijasi</returns>
    [HttpPost("{id}/payments")]
    public async Task<IActionResult> CreatePayment(
        [FromRoute] int id,
        [FromBody] PaymentCreateModel model)
    {
        // Validatsiya tekshiruvi
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // To'lov yaratish
        var result = await _debtService.CreatePaymentAsync(id, model);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }
}
