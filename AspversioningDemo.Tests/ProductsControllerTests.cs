using ApiversioningDemo;
using global::ApiversioningDemo;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace AspversioningDemo.Tests
{

  
    namespace ApiversioningDemo.Tests
    {
        public class ProductsControllerTests
        {
            private readonly ProductsController _controller;

            public ProductsControllerTests()
            {
                _controller = new ProductsController();
            }

            [Fact]
            public void GetV1_ReturnsOkResult_WithProductArray()
            {
                // Arrange

                // Act
                var result = _controller.GetV1();

                // Assert
                var okResult = Assert.IsType<OkObjectResult>(result.Result);

                var products = Assert.IsType<Product[]>(
                    okResult.Value);

                Assert.Equal(2, products.Length);

                Assert.Equal("Keyboard", products[0].Name);
                Assert.Equal("Mouse", products[1].Name);
            }

            [Fact]
            public void GetV2_ReturnsOkResult_WithProductListResponse()
            {
                // Arrange

                // Act
                var result = _controller.GetV2();

                // Assert
                var okResult = Assert.IsType<OkObjectResult>(result.Result);

                var response = Assert.IsType<ProductListResponse>(
                    okResult.Value);

                Assert.Equal(2, response.TotalCount);
                Assert.Equal(2, response.Products.Length);

                Assert.Equal("Keyboard", response.Products[0].Name);
                Assert.Equal("Mouse", response.Products[1].Name);
            }
        }
    }

}
