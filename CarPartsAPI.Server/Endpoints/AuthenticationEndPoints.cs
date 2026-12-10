using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.UseCases.Auth;
using CarPartsAPI.Domain.Enums;
using Microsoft.AspNetCore.Authentication;

namespace CarPartsAPI.Server.Endpoints
{
    public static class AuthenticationEndPoints
    {
        public static IEndpointRouteBuilder MapAuthenticationEndpoints(this IEndpointRouteBuilder endpoints)
        {

            endpoints.MapPost("/Login", async (EmployeeCredentialsDTO request, Login login, HttpContext context) =>
            {
                var employee = await login.FindEmployee(request);

                if (employee == null)
                    return Results.Unauthorized();

                Console.WriteLine("Employee logged in successfully.");

                string userType = employee.Role == EmployeeRoles.admin ? "admin" : "standard";
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, employee.Name),
                    new Claim(ClaimTypes.Sid, employee.Id.ToString()),
                    new Claim("user_type", userType)
                };
                var identity = new ClaimsIdentity(claims, "token");
                var principal = new ClaimsPrincipal(identity);

                await context.SignInAsync("token", principal);
                Console.WriteLine(
                    $"Auth cookie emitted: {context.Response.Headers.ContainsKey("Set-Cookie")}");

                return Results.Ok("Login successful");
            });


            endpoints.MapGet("/logout", async (HttpContext ctx) =>
            {
                await ctx.SignOutAsync("token");
                Console.WriteLine("User logged out.");
                return Results.Ok("Logout success");

            });



            return endpoints;
        }

    }
}
