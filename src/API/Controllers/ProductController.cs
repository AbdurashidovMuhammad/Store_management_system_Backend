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

    /// <summary>
    /// Barcha mahsulotlarni olish
    /// GET /api/products
    /// </summary>
    /// <returns>Mahsulotlar ro'yxati</returns>
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllProducts()
    {
        var result = await _productService.GetAllProductsAsync();

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// ID bo'yicha mahsulotni olish
    /// GET /api/products/{id}
    /// </summary>
    /// <param name="id">Mahsulot ID</param>
    /// <returns>Mahsulot ma'lumotlari</returns>
    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetProductById([FromRoute] int id)
    {
        var result = await _productService.GetProductByIdAsync(id);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Yangi mahsulot yaratish
    /// POST /api/products
    /// </summary>
    /// <param name="model">Yangi mahsulot ma'lumotlari</param>
    /// <returns>Yaratilgan mahsulot</returns>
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

    /// <summary>
    /// Mahsulotni yangilash
    /// PUT /api/products/{id}
    /// </summary>
    /// <param name="id">Mahsulot ID</param>
    /// <param name="model">Yangilangan mahsulot ma'lumotlari</param>
    /// <returns>Yangilangan mahsulot</returns>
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

    /// <summary>
    /// Mahsulotni o'chirish
    /// DELETE /api/products/{id}
    /// </summary>
    /// <param name="id">Mahsulot ID</param>
    /// <returns>O'chirish natijasi</returns>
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
