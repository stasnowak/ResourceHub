using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace ResourceHub.Web.Api.Resources;

[RegisterService<IResourceService>(LifeTime.Scoped)]
internal class ResourceService(ResourceHubDbContext dbContext) : IResourceService
{
    public async Task AddResourceAsync(Resource resource)
    {
        dbContext.Resources.Add(resource);
        await dbContext.SaveChangesAsync();
    }

    public IEnumerable<Resource> GetResources() =>
        dbContext.Resources.AsEnumerable();

    public async ValueTask<Resource?> GetResourceByIdAsync(Guid id) => 
        await dbContext.Resources.FirstOrDefaultAsync(resource => resource.Id == id);
}