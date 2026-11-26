using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using CarPartsAPI.Server.Model;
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
                await repository.AddPost(postFactory.CreatePost("My first post", "This is the content of my first post", DateTime.Now));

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


            return endpoints;
        }
    }
}
