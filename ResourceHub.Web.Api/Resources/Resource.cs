namespace ResourceHub.Web.Api.Resources;

public class Resource
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required ResourceStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}