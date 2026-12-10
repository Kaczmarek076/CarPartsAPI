using CarPartsAPI.Application;
using CarPartsAPI.Infrastructure;
using CarPartsAPI.Server.Configuration;
using CarPartsAPI.Server.Endpoints;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddCookieAuth();
builder.Services.AddCorsPolicy();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("FlutterPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapEmployeeEndpoints();
app.MapPostEndpoints();
app.MapStatisticsEnpoints();
app.MapAuthenticationEndpoints();

app.Run();