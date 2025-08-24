using System.Text.Json.Serialization;

namespace ResourceHub.Web.Api.Resources;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ResourceStatus
{
    Free,
    Inactive,
    Locked
}