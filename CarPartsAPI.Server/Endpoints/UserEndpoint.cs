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
            //------------------------ ny kode til tjek om admin-------------------------------

            // Kontrollerer, om den bruger, der er logget ind,
            // har administratorrettigheder.
            //
            // Anvendes af vores Avalonia-administrationsklient.
            endpoints.MapGet("/checkAdmin", () =>
            {
                // Denne del bliver kun udført, hvis brugeren
                // opfylder kravene i vores admin-policy.
                return Results.Ok("Admin access granted");

            }).RequireAuthorization("admin");

            //------------------------------------------------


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
            
            
            //---------------- Slet medarbejder ----------------

            // Sletter en eksisterende medarbejder ud fra ID.
            // Kræver, at brugeren er logget ind som administrator.
            endpoints.MapDelete("/deleteEmployee/{id}", async (
                string id,
                DeleteEmployee deleteEmployee,
                HttpContext context) =>
            {
                try
                {
                    // Henter ID på den administrator, der er logget ind.
                    var currentEmployeeId =
                        context.User.FindFirst(ClaimTypes.Sid)?.Value;

                    // Forhindrer administratoren i at slette sin egen konto.
                    if (id == currentEmployeeId)
                    {
                        return Results.BadRequest(
                            "Du kan ikke slette din egen medarbejderkonto.");
                    }

                    // Kalder vores eksisterende DeleteEmployee UseCase.
                    var deleted = await deleteEmployee.Execute(id);

                    // Returnerer HTTP 404, hvis medarbejderen ikke findes.
                    if (!deleted)
                    {
                        return Results.NotFound("Employee not found");
                    }

                    // Returnerer HTTP 200, hvis medarbejderen er slettet.
                    return Results.Ok("Employee deleted successfully");
                }
                catch (ArgumentException ex)
                {
                    // Returnerer HTTP 400, hvis ID'et er ugyldigt.
                    return Results.BadRequest(ex.Message);
                }

            }).RequireAuthorization("admin");
            
            
            //---------------- Opdater medarbejder ----------------

// Opdaterer en eksisterende medarbejder ud fra ID.
// Kræver, at brugeren er logget ind som administrator.
            endpoints.MapPut("/updateEmployee/{id}", async (
                string id,
                UpdateEmployeeDTO employeeDto,
                UpdateEmployee updateEmployee,
                HttpContext context) =>
            {
                try
                {
                    // Henter ID på den administrator, der er logget ind.
                    var currentEmployeeId =
                        context.User.FindFirst(ClaimTypes.Sid)?.Value;

                    // Forhindrer administratoren i at fjerne
                    // sine egne administratorrettigheder.
                    if (id == currentEmployeeId &&
                        employeeDto._Role != EmployeeRoles.admin)
                    {
                        return Results.BadRequest(
                            "Du kan ikke fjerne dine egne administratorrettigheder.");
                    }

                    // Sender medarbejderens oplysninger videre
                    // til vores UpdateEmployee UseCase.
                    var updated = await updateEmployee.Execute(id, employeeDto);

                    // Returnerer HTTP 404, hvis medarbejderen ikke findes.
                    if (!updated)
                    {
                        return Results.NotFound("Employee not found");
                    }

                    // Returnerer HTTP 200, hvis medarbejderen er opdateret.
                    return Results.Ok("Employee updated successfully");
                }
                catch (ArgumentException ex)
                {
                    // Returnerer HTTP 400, hvis oplysningerne er ugyldige.
                    return Results.BadRequest(ex.Message);
                }

            }).RequireAuthorization("admin");
            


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