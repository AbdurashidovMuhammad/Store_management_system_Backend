using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Kategoriyalar bilan bog'liq API endpointlar
/// </summary>
[ApiController]
[Route("api/categories")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>
    /// Barcha kategoriyalarni olish
    /// GET /api/categories
    /// </summary>
    /// <returns>Kategoriyalar ro'yxati</returns>
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllCategories()
    {
        var result = await _categoryService.GetAllCategoriesAsync();

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// ID bo'yicha kategoriyani olish
    /// GET /api/categories/{id}
    /// </summary>
    /// <param name="id">Kategoriya ID</param>
    /// <returns>Kategoriya ma'lumotlari</returns>
    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetCategoryById([FromRoute] int id)
    {
        var result = await _categoryService.GetCategoryByIdAsync(id);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }
}
