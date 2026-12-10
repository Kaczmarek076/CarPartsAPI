using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.UseCases;



namespace CarPartsAPI.Server.Endpoints
{
    public static class EmployeeEndpoint
    {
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


            endpoints.MapDelete("/deleteEmployee", async (string id, DeleteEmployee deleteEmployee, HttpContext context) =>
            {
                try
                {
                    var currentEmployeeId =
                  context.User.FindFirst(ClaimTypes.Sid)?.Value;

                    if (id == currentEmployeeId)
                        return Results.BadRequest("Du kan ikke slette din egen medarbejderkonto.");

                    var deleted = await deleteEmployee.Execute(id);
                    if (!deleted)
                        return Results.NotFound("Employee not found");

                    return Results.Ok("Employee deleted successfully");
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
                    var currentEmployeeId =
                        context.User.FindFirst(ClaimTypes.Sid)?.Value;

                    if (id == currentEmployeeId & employeeDto._Role != EmployeeRoles.admin)
                        return Results.BadRequest("Du kan ikke fjerne dine egne administratorrettigheder.");


                    var updated = await updateEmployee.Execute(id, employeeDto);

                    if (!updated)
                        return Results.NotFound("Employee not found");


                    return Results.Ok("Employee updated successfully");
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
