using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.UseCases;

namespace CarPartsAPI.Server.Endpoints
{
    /// <summary>
    /// 
    /// </summary>
    public static class PostEndpoints
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="endpoints"></param>
        /// <returns></returns>
        public static IEndpointRouteBuilder MapPostEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapPost("/createPost", async (CreatePost createPost, ProductDTO productDto) =>
            {
                await createPost.Execute(productDto);
                return Results.Ok("Post created successfully");
            }).RequireAuthorization("standard");


            endpoints.MapGet("/getPost", async (GetPost getPost) =>
            {
                var posts = await getPost.Execute();
                return Results.Ok(posts);
            }).RequireAuthorization("admin");

            return endpoints;
        }
    }
}
