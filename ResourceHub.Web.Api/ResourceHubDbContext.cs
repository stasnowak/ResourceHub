using Microsoft.EntityFrameworkCore;
using ResourceHub.Web.Api.Resources;

namespace ResourceHub.Web.Api;

internal sealed class ResourceHubDbContext : DbContext
{
    public ResourceHubDbContext(DbContextOptions options) : base(options)
    {
        Database.EnsureCreated();
    }

    public DbSet<Resource> Resources { get; set; }
}