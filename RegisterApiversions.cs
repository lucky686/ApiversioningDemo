using Asp.Versioning;

namespace ApiversioningDemo
{
    public static class RegisterApiversions
    {
        public static void RegisterApiVersioning(this IServiceCollection services)
        {
            services.AddApiVersioning(options =>
            {
                // Treat 1.0 as the version when a client does not ask for one.
                options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);

                // Advertise supported + deprecated versions in response headers.
                options.ReportApiVersions = true;

                // Read the version from the URL segment only
                options.ApiVersionReader = new UrlSegmentApiVersionReader();

                //// Header-only versioning
                //options.ApiVersionReader = new HeaderApiVersionReader("X-API-VERSION");

                //Query-string versioning
                //options.ApiVersionReader = new QueryStringApiVersionReader("api-version");

                //options.ApiVersionReader = ApiVersionReader.Combine(new UrlSegmentApiVersionReader(),
                //    new QueryStringApiVersionReader("api-version"), new HeaderApiVersionReader("X-API-VERSION"));

                //Automatically uses the configured default API version when a client does not specify an API version in the request.
                options.AssumeDefaultVersionWhenUnspecified = true;

                options.Policies.Sunset("Products",1.0).Effective(new DateTimeOffset(2026, 12, 31, 0, 0, 0, TimeSpan.Zero)).Link("https://api.example.com/docs/migrating-to-v2")
            .Title("Migration Guide")
            .Type("text/html");

            }).AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

        }
    }
}
