namespace ResourceHub.Web.Api.Brokers;

public interface IDateTimeBroker
{
    DateTimeOffset GetCurrentDateTime();
}