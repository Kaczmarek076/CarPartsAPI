using CarPartsAPI.Domain.Factories;
using CarPartsAPI.Server.Endpoints;
using CarPartsAPI.Server.Repository;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.   
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Builds a service that gives a reference to MovieRepository instance when IMovieRepository is asked for
builder.Services.AddSingleton<IPostRepository, PostRepository>();
builder.Services.AddSingleton<IPostFactory, PostFactory>();

builder.Services.AddSingleton<IUserRepository, UserRepository>();
builder.Services.AddSingleton<IEmployeeFactory, EmployeeFactory>();

// Registrerer vores LoginRepository.
builder.Services.AddSingleton<ILoginRepository, LoginRepository>();

builder.Services.Configure<MongoOptions>(
    builder.Configuration.GetSection(MongoOptions.SectionName));

builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var options = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
    return new MongoClient(options.ConnectionString);
});

builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var options = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
    return sp.GetRequiredService<IMongoClient>().GetDatabase(options.DatabaseName);
});



//---------------------------------------------
// Registrerer CORS, så vores Flutter-klient
// må kommunikere med API'et. ellers vil den ikke starte i crome
builder.Services.AddCors(options =>
{
    options.AddPolicy("FlutterPolicy", policy =>
    {
        policy
            // Tillader requests fra vores Flutter-applikation.
            .WithOrigins("http://localhost:52563")

            // Tillader forskellige HTTP-metoder, såsom GET og POST.
            .AllowAnyMethod()

            // Tillader de nødvendige HTTP-headers.
            .AllowAnyHeader();
    });
});

//-----------------------------------------------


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

    options.AddPolicy("standard", pb =>
    {
        pb.RequireAuthenticatedUser()
          .AddAuthenticationSchemes(AuthScheme)
          .RequireClaim("user_type", "standard", "admin");
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //app.UseHttpsRedirection();
}
// Aktiverer vores CORS-policy.
app.UseCors("FlutterPolicy");

app.MapUserEndpoints();

app.Run();