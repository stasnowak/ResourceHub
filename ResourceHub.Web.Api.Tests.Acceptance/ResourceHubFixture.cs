using FastEndpoints.Testing;
using Testcontainers.PostgreSql;

namespace ResourceHub.Web.Api.Tests.Acceptance;

public class ResourceHubFixture : AppFixture<Program>
{
    protected override async ValueTask PreSetupAsync()
    {
        var postgresContainer = new PostgreSqlBuilder()
            .WithImage("postgres")
            .WithDatabase(Guid.CreateVersion7().ToString("N"))
            .WithUsername("username")
            .WithPassword("password")
            .Build();

        await postgresContainer.StartAsync();

        Environment.SetEnvironmentVariable("ConnectionStrings__resource-hub-db",
            postgresContainer.GetConnectionString());
    }
}