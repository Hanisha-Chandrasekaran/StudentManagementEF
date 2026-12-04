using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace StudentManagementEF.Tests
{
    /// <summary>
    /// Evaluates the real [Authorize] attributes (class + action) of a controller
    /// against a ClaimsPrincipal, using ASP.NET Core's authorization engine.
    /// </summary>
    public static class AuthTestHelper
    {
        public static ClaimsPrincipal UserWithRole(string role)
        {
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, "Test User"),
                new Claim(ClaimTypes.Role, role)
            }, authenticationType: "TestAuth");

            return new ClaimsPrincipal(identity);
        }

        public static ClaimsPrincipal Anonymous() => new(new ClaimsIdentity());

        public static async Task<bool> IsAllowedAsync(Type controllerType, string actionName, ClaimsPrincipal user)
        {
            using var provider = new ServiceCollection()
                .AddLogging()
                .AddAuthorization()
                .BuildServiceProvider();

            var method = controllerType.GetMethod(actionName)
                ?? throw new ArgumentException($"Action '{actionName}' not found.");

            var attributes = controllerType.GetCustomAttributes<AuthorizeAttribute>(true)
                .Concat(method.GetCustomAttributes<AuthorizeAttribute>(true))
                .ToList();

            var policyProvider = provider.GetRequiredService<IAuthorizationPolicyProvider>();
            var policy = await AuthorizationPolicy.CombineAsync(policyProvider, attributes);

            if (policy == null)
                return true;   // no authorization required

            var authService = provider.GetRequiredService<IAuthorizationService>();
            var result = await authService.AuthorizeAsync(user, policy);

            return result.Succeeded;
        }
    }
}
