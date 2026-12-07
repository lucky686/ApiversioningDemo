namespace ApiversioningDemo
{
    public record ProductListResponse(
     Product[] Products,
     int TotalCount);
}
