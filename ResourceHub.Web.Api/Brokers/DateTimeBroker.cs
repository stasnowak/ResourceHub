using FastEndpoints;

namespace ResourceHub.Web.Api.Brokers;

[RegisterService<IDateTimeBroker>(LifeTime.Scoped)]
public class DateTimeBroker : IDateTimeBroker
{
    public DateTimeOffset GetCurrentDateTime() => DateTimeOffset.UtcNow;
}