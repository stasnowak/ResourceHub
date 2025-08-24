using System.Net;
using Bogus;
using FastEndpoints;
using FastEndpoints.Testing;
using ResourceHub.Web.Api.Resources.Contracts;
using ResourceHub.Web.Api.Resources.Endpoints;
using Shouldly;

namespace ResourceHub.Web.Api.Tests.Acceptance.Resources;

public class CreateResourceEndpointTest(ResourceHubFixture resourceHubFixture) : TestBase<ResourceHubFixture>
{
    [Fact]
    public async Task ShouldCreateResourceWhenValidCreateResourceRequest()
    {
        var fakeCreateResourceRequest = new Faker<CreateResourceRequest>()
            .RuleFor(x => x.Name, f => f.Commerce.Product())
            .RuleFor(x => x.Description, f => f.Lorem.Paragraph())
            .Generate();
        
        var message = await resourceHubFixture.Client
            .POSTAsync<CreateResourceEndpoint, CreateResourceRequest>(
                fakeCreateResourceRequest);
        
        message.RequestMessage!.RequestUri!.LocalPath.ShouldBe("/resources");
        message.StatusCode.ShouldBe(HttpStatusCode.Created);
        message.Headers.Location.ShouldNotBeNull();
    }
}