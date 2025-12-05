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

    // Barcha kategoriyalarni olish
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllCategories()
    {
        var result = await _categoryService.GetAllCategoriesAsync();

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    // ID bo'yicha kategoriyani olish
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
