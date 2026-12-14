using System.Security.Claims;
using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.UseCases.Auth;
using CarPartsAPI.Domain.Enums;
using Microsoft.AspNetCore.Authentication;

namespace CarPartsAPI.Server.Endpoints
{
    /// <summary>
    /// Maps the login, admin-check, and logout endpoints.
    /// </summary>
    public static class AuthenticationEndPoints
    {
        private const string AuthScheme = "token";


        /// <summary>
        /// Maps <c>POST /login</c>, <c>GET /checkAdmin</c>, and <c>GET /logout</c>.
        /// </summary>
        /// <param name="endpoints">The endpoint route builder to add the routes to.</param>
        /// <returns>The same endpoint route builder, to allow call chaining.</returns>
        public static IEndpointRouteBuilder MapAuthenticationEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapPost("/login", async (EmployeeCredentialsDTO request, Login login, HttpContext context) =>
            {
                var employee = await login.FindEmployee(request);

                if (employee == null)
                    return Results.Unauthorized();

                string userType = employee.Role == EmployeeRoles.admin ? "admin" : "standard";

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, employee.Name),
                    new Claim(ClaimTypes.Sid, employee.Id),
                    new Claim("user_type", userType)
                };

                var identity = new ClaimsIdentity(claims, AuthScheme);
                var principal = new ClaimsPrincipal(identity);

                await context.SignInAsync(AuthScheme, principal);

                return Results.Ok("Login successful");
            });



            // The admin policy does the check; reaching the handler means the user is an admin.
            // Used by the Avalonia admin client to decide whether to show the admin UI.
            endpoints.MapGet("/checkAdmin", () => Results.Ok("Admin access granted"))
                .RequireAuthorization("admin");

            endpoints.MapGet("/logout", async (HttpContext ctx) =>
            {
                await ctx.SignOutAsync(AuthScheme);

                return Results.Ok("Logout success");
            });

            return endpoints;
        }
    }
}