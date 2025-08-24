using FastEndpoints;
using ResourceHub.Web.Api.Resources.Contracts;

namespace ResourceHub.Web.Api.Resources.Endpoints;

internal class GetResourceEndpoint(IResourceService resourceService) : EndpointWithoutRequest<ResourceResponse>
{
    public override void Configure()
    {
        Get("/resources/{id}");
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
        
        await Send.OkAsync(new ResourceResponse
        {
            Id = resource.Id.ToString("N"),
            Name = resource.Name,
            Description = resource.Description,
            Status = resource.Status
        }, cancellationToken);
    }
}