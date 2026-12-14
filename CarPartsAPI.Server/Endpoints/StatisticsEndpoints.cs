using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Application.UseCases;

namespace CarPartsAPI.Server.Endpoints
{
    /// <summary>
    /// 
    /// </summary>
    public static class StatisticsEndpoints
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="endpoints"></param>
        /// <returns></returns>
        public static IEndpointRouteBuilder MapStatisticsEnpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapGet("/getStatistics", async (GetStatistics getStats) =>
            {
                var stats = await getStats.Execute();
                return Results.Ok(stats);
            });

            return endpoints;
        }
    }
}
