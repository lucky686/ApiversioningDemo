using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace ApiversioningDemo
{
    [ApiController]
    [ApiVersion("1.0",Deprecated =true)]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/[controller]")]

    //[Route("api/[controller]")]
    public class ProductsController:ControllerBase
    {
        private static readonly Product[] Catalog =
   [
       new() { Id = 1, Name = "Keyboard", Price = 79.00m, Sku = "KB-001", LegacyCategory = "Peripherals" },
        new() { Id = 2, Name = "Mouse", Price = 39.00m, Sku = "MS-002", LegacyCategory = "Peripherals" }
   ];

        [HttpGet]
        [MapToApiVersion("1.0")]
        public ActionResult<Product[]> GetV1() => Ok(Catalog);

        [HttpGet]
        [MapToApiVersion("2.0")]
        public ActionResult<ProductListResponse> GetV2() =>
    Ok(new ProductListResponse(Catalog, Catalog.Length));
    }
}
