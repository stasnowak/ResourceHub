using FastEndpoints;

namespace ResourceHub.Web.Api.Brokers;

[RegisterService<IGuidBroker>(LifeTime.Scoped)]
public class GuidBroker : IGuidBroker
{
    public Guid NewGuid() => Guid.CreateVersion7();
}