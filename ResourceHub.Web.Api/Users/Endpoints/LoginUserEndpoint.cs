using FastEndpoints;
using FastEndpoints.Security;

namespace ResourceHub.Web.Api.Users.Endpoints;

public class LoginUserEndpoint : EndpointWithoutRequest
{
    public override void Configure()
    {
        Post("/login");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken cancellationToken)
    {
        await CookieAuth.SignInAsync(u =>
        {
            u.Roles.Add("Admin");
        });
    }
}