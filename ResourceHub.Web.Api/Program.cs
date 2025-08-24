using System.Runtime.CompilerServices;
using FastEndpoints;
using FastEndpoints.Security;
using FastEndpoints.Swagger;

[assembly: InternalsVisibleTo("ResourceHub.Web.Api.Tests.Acceptance")]
namespace ResourceHub.Web.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.AddServiceDefaults();

        builder.AddNpgsqlDbContext<ResourceHubDbContext>("resource-hub-db");

        builder.Services
            .AddAuthenticationCookie(TimeSpan.FromMinutes(10))
            .AddAuthorization()
            .AddFastEndpoints()
            .RegisterServicesFromResourceHubWebApi()
            .SwaggerDocument();

        var app = builder.Build();

        app.MapDefaultEndpoints();

        app.UseAuthentication()
            .UseAuthorization()
            .UseFastEndpoints()
            .UseSwaggerGen();

        app.Run();
    }
}