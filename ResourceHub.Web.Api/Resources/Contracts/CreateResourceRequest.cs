namespace ResourceHub.Web.Api.Resources.Contracts;

public record CreateResourceRequest
{
    public required string Name { get; set; }
    public required string Description { get; set; }
}