using FastEndpoints;
using ResourceHub.Web.Api.Resources.Contracts;

namespace ResourceHub.Web.Api.Resources.Endpoints;

internal class GetResourcesEndpoint(IResourceService resourceService) : EndpointWithoutRequest<List<ResourceResponse>>
{
    public override void Configure()
    {
        Get("/resources");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken cancellationToken)
    {
        var resources = resourceService.GetResources();

        await Send.ResponseAsync(
            resources.Select(x => new ResourceResponse
            {
                Id = x.Id.ToString("N"),
                Name = x.Name,
                Description = x.Description,
                Status = x.Status
            }).ToList(), cancellation: cancellationToken);
    }
}