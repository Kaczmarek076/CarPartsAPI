using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.UseCases;

namespace CarPartsAPI.Server.Endpoints
{
    public static class PostEndpoints
    {
        public static IEndpointRouteBuilder MapPostEndpoints(this IEndpointRouteBuilder endpoints)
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

            return endpoints;
        }
    }
}
