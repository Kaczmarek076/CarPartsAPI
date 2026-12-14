using System.Security.Claims;
using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.UseCases;
using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Server.Endpoints
{
    /// <summary>
    /// Maps the admin-only endpoints for listing, creating, updating, and deleting employees.
    /// </summary>
    public static class EmployeeEndpoint
    {
        /// <summary>
        /// Maps <c>GET /getEmployees</c>, <c>POST /createEmployee</c>,
        /// <c>PUT /updateEmployee/{id}</c>, and <c>DELETE /deleteEmployee/{id}</c>.
        /// All of them require the "admin" authorization policy.
        /// </summary>
        /// <param name="endpoints">The endpoint route builder to add the routes to.</param>
        /// <returns>The same endpoint route builder, to allow call chaining.</returns>
        public static IEndpointRouteBuilder MapEmployeeEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapGet("/getEmployees", async (GetEmployees getEmployees) =>
            {
                var employees = await getEmployees.Execute();

                return Results.Ok(employees);
            }).RequireAuthorization("admin");



            endpoints.MapPost("/createEmployee", async (CreateEmployee createEmployee, EmployeeDTO employeeDto) =>
            {
                try
                {
                    await createEmployee.Execute(employeeDto);

                    return Results.Ok("Employee created successfully");
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            }).RequireAuthorization("admin");



            endpoints.MapPut("/updateEmployee/{id}", async (string id, UpdateEmployeeDTO employeeDto, UpdateEmployee updateEmployee, HttpContext context) =>
            {
                try
                {
                    var currentEmployeeId = context.User.FindFirst(ClaimTypes.Sid)?.Value;

                    // An admin may not demote themselves, so the system always keeps an admin who can fix mistakes.
                    if (id == currentEmployeeId &&
                        employeeDto._Role != EmployeeRoles.admin)
                    {
                        return Results.BadRequest(
                            "Du kan ikke fjerne dine egne administratorrettigheder.");
                    }

                    var updated = await updateEmployee.Execute(id, employeeDto);

                    if (!updated)
                    {
                        return Results.NotFound("Employee not found");
                    }

                    return Results.Ok("Employee updated successfully");
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            }).RequireAuthorization("admin");



            endpoints.MapDelete("/deleteEmployee/{id}", async (string id, DeleteEmployee deleteEmployee, HttpContext context) =>
            {
                try
                {
                    var currentEmployeeId = context.User.FindFirst(ClaimTypes.Sid)?.Value;

                    // An admin may not delete their own account, for the same reason as the demotion check above.
                    if (id == currentEmployeeId)
                    {
                        return Results.BadRequest(
                            "Du kan ikke slette din egen medarbejderkonto.");
                    }

                    var deleted = await deleteEmployee.Execute(id);

                    if (!deleted)
                    {
                        return Results.NotFound("Employee not found");
                    }

                    return Results.Ok("Employee deleted successfully");
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            }).RequireAuthorization("admin");

            return endpoints;
        }
    }
}