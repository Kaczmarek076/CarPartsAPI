using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Application.UseCases;

namespace CarPartsAPI.Server.Endpoints
{
    public static class StatisticsEndpoints
    {

        public static IEndpointRouteBuilder MapStatisticsEnpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapGet("/testGetStats", async (GetStatistics getStats) =>
            {
                var stats = await getStats.Execute();
                return Results.Ok(stats);
            });

            return endpoints;
        }
    }
}
