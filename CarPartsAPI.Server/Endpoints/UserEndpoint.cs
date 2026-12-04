using CarPartsAPI.Server.Model;
using CarPartsAPI.Server.Repository.LoginRepository;
using CarPartsAPI.Server.Repository.PostRepository;
using CarPartsAPI.Server.Service.Factory.PostFactory;
using CarPartsAPI.Server.Endpoints.DTO;
using MongoDB.Bson.IO;

namespace CarPartsAPI.Server.Endpoints
{
    public static class UserEndpoint
    {
        public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapPost("/testPost", async (IPostRepository repository, IPostFactory postFactory) =>
            {
                await repository.AddPost(postFactory.CreatePost
                    ("My first post", 
                    "Test", 23.99m , ProductState.asNew, "VIN123", "Brand1", "Model1", 2020));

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

            
            //-------------------------------------------------
            // Endpoint til oprettelse af et opslag fra Flutter.
            endpoints.MapPost("/createPost", async (
                ProductDTO dto,
                IPostRepository repository,
                IPostFactory postFactory) =>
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
                var post = postFactory.CreatePost(
                    dto.Title,                // Opslagets overskrift.
                   // dto.Content,              // Beskrivelse af reservedelen.
                    dto.Title,                // Reservedelens navn.
                    dto.Price,                // Prisen som decimal.
                    (ProductState)dto.State,  // Konverterer int til enum.
                    dto.Vin,                  // Bilens stelnummer.
                    dto.Brand,                // Bilens mærke.
                    dto.Model,                // Bilens model.
                    dto.Year                  // Bilens årstal.
                );

                // Gemmer opslaget i MongoDB.
                await repository.AddPost(post);

                // Sender en besked tilbage til klienten.
                return Results.Ok("Post created successfully");

            }).DisableAntiforgery();
            
            //---------------------------------------------
            
            
            //----------------------NY TIL MVVM-----------------------
            // Endpoint til at hente alle opslag fra MongoDB.
            // Benyttes af vores Avalonia-klient.
            endpoints.MapGet("/getPosts", async (IPostRepository repository) =>
            {
                // Henter alle opslag fra MongoDB gennem vores repository.
                List<Post> posts = await repository.GetPosts();

                // Udskriver alle opslag i API'ets konsol.
                foreach (var post in posts)
                {
                    Console.WriteLine(post.ToString());
                }

                // Returnerer alle opslag til klienten som JSON.
                return Results.Ok(posts);
            });

//---------------------------------------------

            return endpoints;
            
            
        }
    }
    public record LoginPayload(string Username, string Password);

}
