using System.ComponentModel.DataAnnotations;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        IProductService productService;

        public ProductsController(IProductService productService)
        {
            this.productService = productService;
        }

        // GET: api/<ProductsController>?position=1&skip=10
        // position is the page number (starting at 1), skip is the page size.
        [HttpGet]
        public async Task<ActionResult<ProductsPageDTO>> Get([FromQuery] string? desc, [FromQuery] int?[] categoryids,
            [FromQuery] int? minprice, [FromQuery] int? maxprice,
            [FromQuery, Range(1, 1000000)] int position = 1, [FromQuery, Range(1, 100)] int skip = 10)
        {
            return Ok(await productService.GetProducts(position, skip, desc, categoryids, minprice, maxprice));
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO>> Get(int id)
        {
            ProductDTO? product = await productService.GetProductById(id);
            if (product == null)
                return NotFound();
            return Ok(product);
        }
    }
}
