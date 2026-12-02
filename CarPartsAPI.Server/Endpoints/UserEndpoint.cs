using CarPartsAPI.Server.Model;
using CarPartsAPI.Server.Repository.LoginRepository;
using CarPartsAPI.Server.Repository.PostRepository;
using CarPartsAPI.Server.Service.Factory.PostFactory;
using System.Security.Claims;

namespace CarPartsAPI.Server.Endpoints
{
    public static class UserEndpoint
    {
        public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapPost("/testPost", async (IPostRepository repository, IPostFactory postFactory, ClaimsPrincipal user) =>
            {
                // Check if the user has the required claim
                if (!user.HasClaim("user_type", "admin"))
                {
                    return Results.Unauthorized();
                }

                await repository.AddPost(postFactory.CreatePost
                    ("My first post", "This is the content of my first post",
                    "Test", 23, ProductState.asNew, "VIN123", "Brand1", "Model1", 2020));

                return Results.Ok("Post created successfully");
            }).DisableAntiforgery().RequireAuthorization("admin");



            endpoints.MapGet("/testGet", async (IPostRepository repository, ClaimsPrincipal user) =>
            {
                // Check if the user has the required claim
                if (!user.HasClaim("user_type", "standard"))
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


            endpoints.MapGet("/Login/", async (ILoginRepository loginRepository, string username, string password) =>
            {

                //if(await loginRepository.LoginSuccesfull(new EmployeeCredentials(username, password)))
                return Results.Ok("Login successful");

                return Results.Unauthorized();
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

            return endpoints;
        }
    }
    public record LoginPayload(string Username, string Password);

}
