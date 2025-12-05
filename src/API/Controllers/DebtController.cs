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

    // Barcha qarzdor mijozlar ro'yxatini olish
    [HttpGet("debtors")]
    public async Task<IActionResult> GetAllDebtors()
    {
        // Barcha qarzdor mijozlarni olish
        var result = await _debtService.GetAllDebtorsAsync();

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    // Bitta mijozning qarz ma'lumotlarini olish
    [HttpGet("{id}/debts")]
    public async Task<IActionResult> GetCustomerDebts([FromRoute] int id)
    {
        // Mijoz qarzlarini olish
        var result = await _debtService.GetCustomerDebtsAsync(id);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    // Mijoz qarziga to'lov kiritish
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
