namespace ResourceHub.Web.Api.Resources;

public interface IResourceService
{
    Task AddResourceAsync(Resource resource);
    IEnumerable<Resource> GetResources();
    ValueTask<Resource?> GetResourceByIdAsync(Guid id);
}