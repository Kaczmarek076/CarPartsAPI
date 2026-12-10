using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.UseCases;
using CarPartsAPI.Domain.Enums;
using System.Security.Claims;

namespace CarPartsAPI.Server.Endpoints
{
    public static class EmployeeEndpoint
    {
        public static IEndpointRouteBuilder MapEmployeeEndpoints(
            this IEndpointRouteBuilder endpoints)
        {
            
            // ------- ved ikke om den skal med eller ej--------------
            
            endpoints.MapPost("/TestEmployee", async (
                CreateEmployee createEmployee,
                EmployeeDTO employeeDto) =>
            {
                await createEmployee.Execute(employeeDto);

                Console.WriteLine(employeeDto.ToString());

                return Results.Ok("Employee created successfully");
            });
            

            
            //---------------- Hent medarbejdere ----------------

            // Henter alle medarbejdere.
            // Kræver, at brugeren er logget ind som administrator.
            endpoints.MapGet("/getEmployees", async (
                GetEmployees getEmployees) =>
            {
                var employees = await getEmployees.Execute();

                return Results.Ok(employees);

            }).RequireAuthorization("admin");


            //---------------- Opret medarbejder ----------------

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
                    var updated = await updateEmployee.Execute(
                        id, employeeDto);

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

            


            return endpoints;
        }
    }
}