using FastEndpoints;

namespace ResourceHub.Web.Api.Resources.Endpoints;

internal class LockResourceEndpoint(IResourceService resourceService) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Post("/resources/{id}/lock");
        AllowAnonymous();
    }
    
    public override async Task HandleAsync(CancellationToken cancellationToken)
    {
        var id = Route<Guid>("id");
        var resource = await resourceService.GetResourceByIdAsync(id);
        
        if (resource is null)
        {
            await Send.NotFoundAsync(cancellationToken);
            return;
        }

        if (resource.Status != ResourceStatus.Free)
        {
            ThrowError("Resource is not free to be locked");
        }
        
        resource.Status = ResourceStatus.Locked;
        await Send.OkAsync(cancellation: cancellationToken);
    }
}