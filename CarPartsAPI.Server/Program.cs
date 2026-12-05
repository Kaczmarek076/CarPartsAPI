using CarPartsAPI.Application;
using CarPartsAPI.Infrastructure;
using CarPartsAPI.Server.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.   
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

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