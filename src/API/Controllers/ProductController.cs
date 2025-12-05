using Application.Models.Products;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Mahsulotlar bilan bog'liq API endpointlar
/// </summary>
[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    // Barcha mahsulotlarni olish
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllProducts()
    {
        var result = await _productService.GetAllProductsAsync();

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    // ID bo'yicha mahsulotni olish
    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetProductById([FromRoute] int id)
    {
        var result = await _productService.GetProductByIdAsync(id);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    // Yangi mahsulot yaratish
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> CreateProduct([FromBody] ProductCreateModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _productService.CreateProductAsync(model);

        if (!result.Succeeded)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetProductById), new { id = result.Result.Id }, result);
    }

    // Mahsulotni yangilash
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> UpdateProduct([FromRoute] int id, [FromBody] ProductUpdateModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _productService.UpdateProductAsync(id, model);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    // Mahsulotni o'chirish
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteProduct([FromRoute] int id)
    {
        var result = await _productService.DeleteProductAsync(id);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }
}
