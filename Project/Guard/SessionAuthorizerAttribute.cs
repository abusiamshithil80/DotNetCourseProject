using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CertVerify.Guard;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class SessionAuthorizerAttribute : Attribute, IAsyncAuthorizationFilter
{
    private readonly string? _requiredRole;

    public SessionAuthorizerAttribute() { }

    public SessionAuthorizerAttribute(string requiredRole) => _requiredRole = requiredRole;

    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var session = context.HttpContext.Session;
        var email = session.GetString("email");
        if (string.IsNullOrWhiteSpace(email))
        {
            context.Result = new UnauthorizedObjectResult(new { message = "Login is required." });
            return Task.CompletedTask;
        }

        if (_requiredRole is not null &&
            !string.Equals(session.GetString("role"), _requiredRole, StringComparison.OrdinalIgnoreCase))
        {
            context.Result = new ObjectResult(new { message = "Your role cannot access this resource." })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }

        return Task.CompletedTask;
    }
}
