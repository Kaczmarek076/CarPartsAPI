using CarPartsAPI.Application.UseCases;

namespace CarPartsAPI.Server.Endpoints
{
    /// <summary>
    /// Maps the endpoint for retrieving post statistics.
    /// </summary>
    public static class StatisticsEndpoints
    {
        /// <summary>
        /// Maps <c>GET /getStatistics</c>, which returns the number of posts per month for each year.
        /// The route does not require authentication.
        /// </summary>
        /// <param name="endpoints">The endpoint route builder to add the route to.</param>
        /// <returns>The same endpoint route builder, to allow call chaining.</returns>
        public static IEndpointRouteBuilder MapStatisticsEndpoints(this IEndpointRouteBuilder endpoints)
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