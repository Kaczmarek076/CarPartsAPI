using CarPartsAPI.Server.Endpoints.DTO;
using CarPartsAPI.Server.Model;
using CarPartsAPI.Server.Model.Posts;
using CarPartsAPI.Server.Model.User;
using CarPartsAPI.Server.Model.Users;
using CarPartsAPI.Server.Repository.LoginRepository;
using CarPartsAPI.Server.Repository.PostRepository;
using CarPartsAPI.Server.Repository.UserRepository;
using CarPartsAPI.Server.Service.Factory.PostFactory;
using CarPartsAPI.Server.Service.Factory.UserFactory;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;


namespace CarPartsAPI.Server.Endpoints
{
    public static class UserEndpoint
    {
        public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapPost("/testPost", async (IPostRepository repository, IPostFactory postFactory, ClaimsPrincipal user) =>
            {
                if (!user.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }
                await repository.AddPost(postFactory.CreatePost
                    ("My first post",
                    "Test", 23.99m, ProductState.asNew, "VIN123", "Brand1", "Model1", 2020));

                return Results.Ok("Post created successfully");
            }).RequireAuthorization("admin");



            endpoints.MapGet("/testGet", async (IPostRepository repository, ClaimsPrincipal user) =>
            {
                if (!user.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }

                List<Post> posts = await repository.GetPosts();
                foreach (var post in posts)
                {
                    Console.WriteLine(post.ToString());
                }
                return Results.Ok("Post retrieved successfully");
            }).RequireAuthorization("standard");


            endpoints.MapGet("/Login", async (string username, string password, ILoginRepository loginRepository, HttpContext context) =>
            {
                // Validate user credentials
                Employee? employee = await loginRepository.LoginSuccesfull(new EmployeeCredentials(username, password));

                if (employee == null)
                {
                    return Results.Unauthorized();
                }

                // Determine user role
                string userType = employee._Role == EmployeeRoles.Admin? "admin" : "standard";

                // Create claims
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, employee._Credentials._Username),
                    new Claim("user_type", userType)
                };

                var identity = new ClaimsIdentity(claims, "token");
                var principal = new ClaimsPrincipal(identity);

                // Sign in user
                await context.SignInAsync("token", principal);

                return Results.Ok("Login successful");
            });


            endpoints.MapPost("/TestEmployee", async (IEmployeeFactory employeeFactory, IUserRepository repository) =>
            {
                await repository.AddEmployee(employeeFactory.CreateEmployee(
                    "Standard Employee", EmployeeRoles.Standard,
                    "doejohn", "password123",
                    "123 Main St", "Cityville", "12345"));

                return Results.Ok("Employee created successfully");
            });




            endpoints.MapPost("/testFlutter{number}", async (string number) =>
            {
                Console.WriteLine(number);

                return Results.Ok("Post created successfully");
            }).DisableAntiforgery();


            endpoints.MapPost("/testAvalonia", async (LoginPayload payload) =>
            {
                Console.WriteLine(payload.Username);
                Console.WriteLine(payload.Password);

                return Results.Ok("Post created successfully");
            }).DisableAntiforgery();


            endpoints.MapPost("/createPost", async (ProductDTO dto, IPostRepository repository, IPostFactory postFactory) =>
            {
                // Kontrollerer, om varens stand findes i vores enum.
                if (!Enum.IsDefined(typeof(ProductState), dto.State))
                {
                    return Results.BadRequest("Invalid product state");
                }

                // Kontrollerer, at prisen ikke er negativ.
                if (dto.Price < 0)
                {
                    return Results.BadRequest("Invalid product price");
                }

                // Opretter et nyt opslag ved hjælp af vores PostFactory.
                var post = postFactory.CreatePost(dto.Title, dto.Title, dto.Price,
                    (ProductState)dto.State, dto.Vin, dto.Brand, dto.Model, dto.Year);

                // Gemmer opslaget i MongoDB.
                await repository.AddPost(post);

                // Sender en besked tilbage til klienten.
                return Results.Ok("Post created successfully");

            }).DisableAntiforgery();



            endpoints.MapGet("/logout", async (HttpContext ctx) =>
            {
                await ctx.SignOutAsync("token");
                return Results.Ok("Logout success");

            }).RequireAuthorization("standard");



            return endpoints;

        }


    }
    public record LoginPayload(string Username, string Password);

}
