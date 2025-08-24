using FastEndpoints;
using ResourceHub.Web.Api.Brokers;
using ResourceHub.Web.Api.Resources.Contracts;

namespace ResourceHub.Web.Api.Resources.Endpoints;

public class CreateResourceEndpoint(
    IResourceService resourceService,
    IDateTimeBroker dateTimeBroker,
    IGuidBroker guidBroker)
    : Endpoint<CreateResourceRequest>
{
    public override void Configure()
    {
        Post("/resources");
        AllowAnonymous();
        Summary(s =>
        {
            s.ExampleRequest = new CreateResourceRequest
                { Name = "SQL Server 2019 - DEV", Description = "IP: 192.168.1.100" };
        });
    }

    public override async Task HandleAsync(
        CreateResourceRequest request,
        CancellationToken cancellationToken)
    {
        var resource = new Resource
        {
            Id = guidBroker.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            CreatedAt = dateTimeBroker.GetCurrentDateTime(), 
            Status = ResourceStatus.Free
        };

        await resourceService.AddResourceAsync(resource);

        await Send.CreatedAtAsync<GetResourceEndpoint>(
            new { Id = resource.Id.ToString("N") }
            , cancellation: cancellationToken);
    }
}