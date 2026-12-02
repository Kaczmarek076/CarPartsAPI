using CarPartsAPI.Server.Endpoints;
using CarPartsAPI.Server.Repository.PostRepository;
using CarPartsAPI.Server.Service.Factory.PostFactory;
var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Builds a service that gives a reference to MovieRepository instance when IMovieRepository is asked for
builder.Services.AddSingleton<IPostRepository, PostRepository>();
builder.Services.AddSingleton<IPostFactory, PostFactory>();

const String AuthScheme = "token";

builder.Services.AddAuthentication(AuthScheme)
    .AddCookie(AuthScheme, Options =>
    {
        Options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
        Options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("standard", pb =>
    {
        pb.RequireAuthenticatedUser()
          .AddAuthenticationSchemes(AuthScheme)
          .RequireClaim("user_type", "standard");
    });

    options.AddPolicy("admin", pb =>
    {
        pb.RequireAuthenticatedUser()
          .AddAuthenticationSchemes(AuthScheme)
          .RequireClaim("user_type", "admin");
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //app.UseHttpsRedirection();
}

app.MapUserEndpoints();

app.Run();