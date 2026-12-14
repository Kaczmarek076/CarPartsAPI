using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.UseCases;

namespace CarPartsAPI.Server.Endpoints
{
    /// <summary>
    /// Maps the endpoints for creating and listing posts.
    /// </summary>
    public static class PostEndpoints
    {
        /// <summary>
        /// Maps <c>POST /createPost</c>, which requires the "standard" policy,
        /// and <c>GET /getPost</c>, which requires the "admin" policy.
        /// </summary>
        /// <param name="endpoints">The endpoint route builder to add the routes to.</param>
        /// <returns>The same endpoint route builder, to allow call chaining.</returns>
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