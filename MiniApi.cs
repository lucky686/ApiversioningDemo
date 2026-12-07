namespace ApiversioningDemo
{
    public static class MiniApi
    {
        private static readonly Product[] Catalog =
   [
       new() { Id = 1, Name = "Keyboard", Price = 79.00m, Sku = "KB-001", LegacyCategory = "Peripherals" },
        new() { Id = 2, Name = "Mouse", Price = 39.00m, Sku = "MS-002", LegacyCategory = "Peripherals" }
   ];
        public static void MiniApiConfigure(this IEndpointRouteBuilder app)
        {
            var productsApi = app.NewVersionedApi("Products");

            var productv1 = productsApi.MapGroup("api/v{version:apiVersion}/products").HasDeprecatedApiVersion(1.0);

            var productv2 = productsApi.MapGroup("api/v{version:apiVersion}/products").HasApiVersion(2.0);

            productv1.MapGet("/", () => TypedResults.Ok(Catalog));

            productv2.MapGet("/", () =>
     TypedResults.Ok(new ProductListResponse(Catalog, Catalog.Length)));
        }
    }
}
