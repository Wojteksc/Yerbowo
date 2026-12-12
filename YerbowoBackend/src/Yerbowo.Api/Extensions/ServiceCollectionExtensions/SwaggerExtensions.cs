namespace Yerbowo.Api.Extensions.ServiceCollectionExtensions;

public static class SwaggerExtensions
{
    public static void AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Yerbowo API", Version = "v1" });

            var schemeName = JwtBearerDefaults.AuthenticationScheme;

            c.AddSecurityDefinition(schemeName, new OpenApiSecurityScheme
            {
                BearerFormat = "JWT",
                Name = "JWT Authentication",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = schemeName,
                Description = "Put **_ONLY_** your JWT Bearer token on textbox below!"
            });

            c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(schemeName, document)] = []
            });
        });
    }
}
