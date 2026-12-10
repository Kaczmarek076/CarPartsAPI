using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.UseCases;
using CarPartsAPI.Application.UseCases.Auth;
using CarPartsAPI.Domain.Enums;
using CarPartsAPI.Domain.ValueObjects;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;


namespace CarPartsAPI.Server.Endpoints
{
    public static class UserEndpoint
    {
        public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapPost("/testPost", async (CreatePost createPost, ProductDTO productDto) =>
            {
                await createPost.Execute(productDto);

                return Results.Ok("Post created successfully");
            }).RequireAuthorization("standard");


            endpoints.MapGet("/testGet", async (GetPost getPost) =>
            {
                var posts = await getPost.Execute();
                return Results.Ok(posts);
            }).RequireAuthorization("admin");


            endpoints.MapPost("/Login", async (EmployeeCredentialsDTO request, Login login, HttpContext context) =>
            {
                var employee = await login.FindEmployee(new EmployeeCredentials(request._Username, request._Password));

                if (employee == null)
                    return Results.Unauthorized();

                Console.WriteLine("Employee logged in successfully.");

                string userType = employee._Role == EmployeeRoles.admin ? "admin" : "standard";
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, employee._Name),
                    new Claim(ClaimTypes.Sid, employee._Id.ToString()),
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

            endpoints.MapPost("/TestEmployee", async (CreateEmployee createEmployee, EmployeeDTO employeeDto) =>
            {
                await createEmployee.Execute(employeeDto);

                Console.WriteLine(employeeDto.ToString());
                return Results.Ok("Employee created successfully");
            });

            endpoints.MapGet("/testGetStats", async (GetStatistics getStats) =>
            {
                var stats = await getStats.Execute();
                return Results.Ok(stats);
            }); 
            
            endpoints.MapPost("/testPostStats", async (UpdateStatistics upadteStats, PostDTO post) =>
            {
                upadteStats.AddPost(post, post._DateTime);
                return Results.Ok("Post added to stats");
            });

            /*
            endpoints.MapPost("/testFlutter", async (string number) =>
            {
                Console.WriteLine(number);

                return Results.Ok("Post created successfully");
            }).DisableAntiforgery();


            endpoints.MapPost("/testAvalonia", async () =>
            {
                /*
                Console.WriteLine(credentials._Username);
                Console.WriteLine(credentials._Password);

                return Results.Ok("Post created successfully");
                
            }).DisableAntiforgery();


          */

            return endpoints;

        }


    }
}
