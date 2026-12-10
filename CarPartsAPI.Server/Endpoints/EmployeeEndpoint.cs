using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.UseCases;



namespace CarPartsAPI.Server.Endpoints
{
    public static class EmployeeEndpoint
    {
        public static IEndpointRouteBuilder MapEmployeeEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapPost("/TestEmployee", async (CreateEmployee createEmployee, EmployeeDTO employeeDto) =>
            {
                await createEmployee.Execute(employeeDto);

                Console.WriteLine(employeeDto.ToString());
                return Results.Ok("Employee created successfully");
            });

            /*
            endpoints.MapPost("/updateEmployee", async (CreateEmployee createEmployee, EmployeeDTO employeeDto) =>
            {
                await createEmployee.Execute(employeeDto);

                Console.WriteLine(employeeDto.ToString());
                return Results.Ok("Employee created successfully");
            });
            */
          
         
            return endpoints;

        }


    }
}
