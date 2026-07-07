using Ecommerce.Application.contracts;
using Ecommerce.Application.Dtos.ProductDtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(IProductService productService) : ApiBaseController
    {
        public async Task<ActionResult<IReadOnlyList<ProductDtos>>> GetAllProducts(int? typeId,int? brandId,string? nameOfProduct ,CancellationToken token = default)
        {
            var product = await productService.GetAllProductAsync(typeId,brandId, nameOfProduct, token);
            var result = ToActionResult(product);
            return result;

        }
        [HttpGet("Brand")]
        public async Task<ActionResult<IReadOnlyList<BrandDtos>>> GetAllBrand(CancellationToken token = default)
        {
            var Brand = await productService.GetAllProductBrandsAsync(token);
            var result = ToActionResult(Brand);
            return result;

        }
        [HttpGet("Type")]
        public async Task<ActionResult<IReadOnlyList<TypeDtos>>> GetAllType(CancellationToken token = default)
        {
            var types = await productService.GetAllProductTypesAsync(token);
            var result = ToActionResult(types);
            return result;

        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDtos>> GetProductById(int id, CancellationToken token = default)
        {
            var product = await productService.GetProductByIdAsync(id, token);
            var result = ToActionResult(product);
            return result;
        }
    }
}
 