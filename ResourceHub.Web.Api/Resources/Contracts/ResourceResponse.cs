namespace ResourceHub.Web.Api.Resources.Contracts;

public record ResourceResponse
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required ResourceStatus Status { get; set; }
}