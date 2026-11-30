using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using CarPartsAPI.Server.Model;
using CarPartsAPI.Server.Model.User;
using CarPartsAPI.Server.Model.Users;
using CarPartsAPI.Server.Repository.LoginRepository;
using CarPartsAPI.Server.Repository.PostRepository;
using CarPartsAPI.Server.Service.Factory.PostFactory;

namespace CarPartsAPI.Server.Endpoints
{
    public static class UserEndpoint
    {
        public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapPost("/testPost", async (IPostRepository repository, IPostFactory postFactory) =>
            {
                await repository.AddPost(postFactory.CreatePost
                    ("My first post", "This is the content of my first post", DateTime.Now, 
                    "Test", 23, ProductState.asNew, "VIN123", "Brand1", "Model1", 2020));

                return Results.Ok("Post created successfully");
            }).DisableAntiforgery();



            endpoints.MapGet("/testGet", async (IPostRepository repository) =>
            {
                List<Post> posts = await repository.GetPosts();
                foreach (var post in posts)
                {
                    Console.WriteLine(post.ToString());
                }
                return Results.Ok("Post retrieved successfully");
            });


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
