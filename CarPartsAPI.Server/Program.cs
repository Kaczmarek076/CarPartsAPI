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

//var flutterWebPath = Path.GetFullPath(
  //  Path.Combine(builder.Environment.ContentRootPath, "..", "your_flutter_app", "build", "web")
  var flutterWebPath = Path.GetFullPath(
      @"C:\Users\micha\RiderProjects\carparts2\build\web"
);

app.UseDefaultFiles(new DefaultFilesOptions
{
    FileProvider = new PhysicalFileProvider(flutterWebPath)
});

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(flutterWebPath)
});

app.UseCors("FlutterPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapUserEndpoints();

app.Run();