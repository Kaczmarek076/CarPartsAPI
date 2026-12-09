using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.UseCases;
using CarPartsAPI.Application.UseCases.Auth;
using CarPartsAPI.Domain.Enums;
using CarPartsAPI.Domain.ValueObjects;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;


namespace CarPartsAPI.Server.Endpoints
{
    public static class UserEndpoint
    {
        public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder endpoints)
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


            //--------------------------------------------------------
            // Midlertidigt endpoint til test af Avalonia-klienten.
            // Skal fjernes, når login og authorization fungerer.
            endpoints.MapGet("/testGetAvalonia", async (
                GetPost getPost,
                IWebHostEnvironment environment) =>
            {
                // Endpointet må kun anvendes under udvikling.
                if (!environment.IsDevelopment())
                {
                    return Results.NotFound();
                }

                // Henter alle opslag gennem vores use case.
                var posts = await getPost.Execute();

                // Returnerer opslagene som JSON.
                return Results.Ok(posts);
            });

            //--------------------------------------------------------
            //--------------------------------------------------------


            endpoints.MapPost("/Login", async (EmployeeCredentialsDTO request, Login login, HttpContext context) =>
            {
                var employee = await login.FindEmployee(
                    new EmployeeCredentials(request._Username, request._Password));

                if (employee == null)
                    return Results.Unauthorized();

                Console.WriteLine("Employee logged in successfully.");

                string userType = employee._Role == EmployeeRoles.admin ? "admin" : "standard";

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, employee._Name),
                    new Claim(ClaimTypes.Sid, employee._Id.ToString()),
                    new Claim("user_type", userType)
                };

                var identity = new ClaimsIdentity(claims, "token");
                var principal = new ClaimsPrincipal(identity);

                await context.SignInAsync("token", principal);

                return Results.Ok("Login successful");
            });


            endpoints.MapGet("/logout", async (HttpContext ctx) =>
            {
                await ctx.SignOutAsync("token");
                Console.WriteLine("User logged out.");
                return Results.Ok("Logout success");
            });


            endpoints.MapPost("/TestEmployee", async (CreateEmployee createEmployee, EmployeeDTO employeeDto) =>
            {
                await createEmployee.Execute(employeeDto);

                Console.WriteLine(employeeDto.ToString());
                return Results.Ok("Employee created successfully");
            });


            //------------------------ny-------------------
            // Henter alle medarbejdere.
            // Kræver, at brugeren er logget ind som administrator.
            endpoints.MapGet("/getEmployees", async (
                GetEmployees getEmployees) =>
            {
                var employees = await getEmployees.Execute();

                return Results.Ok(employees);
            }).RequireAuthorization("admin");


            //--------------------------------------------------------
            // Midlertidigt endpoint til test af medarbejdere i Avalonia.
            // Skal fjernes, når login og authorization fungerer.
            endpoints.MapGet("/testGetEmployeesAvalonia", async (
                GetEmployees getEmployees,
                IWebHostEnvironment environment) =>
            {
                // Endpointet må kun anvendes under udvikling.
                if (!environment.IsDevelopment())
                {
                    return Results.NotFound();
                }

                // Henter alle medarbejdere gennem vores UseCase.
                var employees = await getEmployees.Execute();

                // Returnerer medarbejderne som JSON.
                return Results.Ok(employees);
            });

            //--------------------------------------------------------


            //------------------------NY KODE START------------------------

            
            // Opretter en ny medarbejder.
            // Kræver, at brugeren er logget ind som administrator.
            endpoints.MapPost("/createEmployee", async (
                CreateEmployee createEmployee,
                EmployeeDTO employeeDto) =>
            {
                try
                {
                    // Sender medarbejderens oplysninger videre
                    // til vores eksisterende CreateEmployee UseCase.
                    await createEmployee.Execute(employeeDto);

                    // Returnerer HTTP 200, hvis medarbejderen er oprettet.
                    return Results.Ok("Employee created successfully");
                }
                catch (ArgumentException ex)
                {
                    // Returnerer HTTP 400, hvis oplysningerne er ugyldige.
                    return Results.BadRequest(ex.Message);
                }

            }).RequireAuthorization("admin");


            //--------------------------------------------------------
            // Opdaterer en eksisterende medarbejders navn
            // og eventuelt adgangskode.
            // Kræver, at brugeren er logget ind som administrator.
            endpoints.MapPut("/updateEmployee/{id}", async (
                string id,
                UpdateEmployee updateEmployee,
                UpdateEmployeeDTO employeeDto) =>
            {
                // Kontrollerer, at medarbejderens navn er angivet.
                if (string.IsNullOrWhiteSpace(employeeDto._Name))
                {
                    return Results.BadRequest("Name is required");
                }

                // Sender medarbejderens ID og de nye oplysninger
                // videre til vores UpdateEmployee UseCase.
                var updated = await updateEmployee.Execute(id, employeeDto);

                // Returnerer HTTP 404, hvis medarbejderen ikke findes.
                if (!updated)
                {
                    return Results.NotFound("Employee not found");
                }

                // Returnerer HTTP 200, hvis opdateringen er gennemført.
                return Results.Ok("Employee updated successfully");

            }).RequireAuthorization("admin");


            //--------------------------------------------------------
            // Sletter en eksisterende medarbejder ud fra ID.
            // Kræver, at brugeren er logget ind som administrator.
            endpoints.MapDelete("/deleteEmployee/{id}", async (
                string id,
                DeleteEmployee deleteEmployee) =>
            {
                // Sender medarbejderens ID videre
                // til vores DeleteEmployee UseCase.
                var deleted = await deleteEmployee.Execute(id);

                // Returnerer HTTP 404, hvis medarbejderen ikke findes.
                if (!deleted)
                {
                    return Results.NotFound("Employee not found");
                }

                // Returnerer HTTP 200, hvis medarbejderen er slettet.
                return Results.Ok("Employee deleted successfully");

            }).RequireAuthorization("admin");


            //------------------------NY KODE SLUT-------------------------
            
            //------------------------MIDLERTIDIG AVALONIA TEST START------------------------

// Midlertidigt endpoint til oprettelse af medarbejdere i Avalonia.
// Skal fjernes, når login og authorization fungerer.
endpoints.MapPost("/testCreateEmployeeAvalonia", async (
    CreateEmployee createEmployee,
    EmployeeDTO employeeDto,
    IWebHostEnvironment environment,
    HttpContext context) =>
{
    // Endpointet må kun anvendes under lokal udvikling.
    if (!environment.IsDevelopment() ||
        context.Connection.RemoteIpAddress is not { } ip ||
        !System.Net.IPAddress.IsLoopback(ip))
    {
        return Results.NotFound();
    }

    try
    {
        // Sender medarbejderens oplysninger videre
        // til vores eksisterende CreateEmployee UseCase.
        await createEmployee.Execute(employeeDto);

        // Returnerer HTTP 200, hvis medarbejderen er oprettet.
        return Results.Ok("Employee created successfully");
    }
    catch (ArgumentException ex)
    {
        // Returnerer HTTP 400, hvis oplysningerne er ugyldige.
        return Results.BadRequest(ex.Message);
    }
});


//--------------------------------------------------------

// Midlertidigt endpoint til opdatering af medarbejdere i Avalonia.
// Skal fjernes, når login og authorization fungerer.
endpoints.MapPut("/testUpdateEmployeeAvalonia/{id}", async (
    string id,
    UpdateEmployee updateEmployee,
    UpdateEmployeeDTO employeeDto,
    IWebHostEnvironment environment,
    HttpContext context) =>
{
    // Endpointet må kun anvendes under lokal udvikling.
    if (!environment.IsDevelopment() ||
        context.Connection.RemoteIpAddress is not { } ip ||
        !System.Net.IPAddress.IsLoopback(ip))
    {
        return Results.NotFound();
    }

    // Kontrollerer, at medarbejderens navn er angivet.
    if (string.IsNullOrWhiteSpace(employeeDto._Name))
    {
        return Results.BadRequest("Name is required");
    }

    // Sender medarbejderens ID og de nye oplysninger
    // videre til vores UpdateEmployee UseCase.
    var updated = await updateEmployee.Execute(id, employeeDto);

    // Returnerer HTTP 404, hvis medarbejderen ikke findes.
    if (!updated)
    {
        return Results.NotFound("Employee not found");
    }

    // Returnerer HTTP 200, hvis opdateringen er gennemført.
    return Results.Ok("Employee updated successfully");
});


//--------------------------------------------------------

// Midlertidigt endpoint til sletning af medarbejdere i Avalonia.
// Skal fjernes, når login og authorization fungerer.
endpoints.MapDelete("/testDeleteEmployeeAvalonia/{id}", async (
    string id,
    DeleteEmployee deleteEmployee,
    IWebHostEnvironment environment,
    HttpContext context) =>
{
    // Endpointet må kun anvendes under lokal udvikling.
    if (!environment.IsDevelopment() ||
        context.Connection.RemoteIpAddress is not { } ip ||
        !System.Net.IPAddress.IsLoopback(ip))
    {
        return Results.NotFound();
    }

    // Sender medarbejderens ID videre
    // til vores DeleteEmployee UseCase.
    var deleted = await deleteEmployee.Execute(id);

    // Returnerer HTTP 404, hvis medarbejderen ikke findes.
    if (!deleted)
    {
        return Results.NotFound("Employee not found");
    }

    // Returnerer HTTP 200, hvis medarbejderen er slettet.
    return Results.Ok("Employee deleted successfully");
});


//------------------------MIDLERTIDIG AVALONIA TEST SLUT------------------------


            /*
            endpoints.MapPost("/testFlutter", async (string number) =>
            {
                Console.WriteLine(number);

                return Results.Ok("Post created successfully");
            }).DisableAntiforgery();


            endpoints.MapPost("/testAvalonia", async () =>
            {
                /*
                Console.WriteLine(credentials._Username);
                Console.WriteLine(credentials._Password);

                return Results.Ok("Post created successfully");

            }).DisableAntiforgery();


            */

            return endpoints;
        }
    }
}