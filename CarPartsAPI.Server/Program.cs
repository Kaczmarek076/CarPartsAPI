using CarPartsAPI.Application;
using CarPartsAPI.Infrastructure;
using CarPartsAPI.Server.Configuration;
using CarPartsAPI.Server.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.   
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddCorsPolicy();
builder.Services.AddCookieAuth();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
}

app.UseCors("FlutterPolicy");
app.MapUserEndpoints();

app.Run();