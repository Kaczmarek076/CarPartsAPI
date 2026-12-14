using CarPartsAPI.Application;
using CarPartsAPI.Infrastructure;
using CarPartsAPI.Server.Configuration;
using CarPartsAPI.Server.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddCookieAuth();
builder.Services.AddCorsPolicy();

var app = builder.Build();

// The OpenAPI document is only exposed in development.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Order matters: CORS must run first so preflight requests are answered,
// and authentication must run before authorization.
app.UseCors("FlutterPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapEmployeeEndpoints();
app.MapPostEndpoints();
app.MapStatisticsEndpoints();
app.MapAuthenticationEndpoints();

app.Run();