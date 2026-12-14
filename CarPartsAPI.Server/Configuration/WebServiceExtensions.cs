namespace CarPartsAPI.Server.Configuration
{
    /// <summary>
    /// Extension methods that register the web server's CORS and authentication services.
    /// </summary>
    internal static class WebServiceExtensions
    {
        private const string AuthScheme = "token";


        /// <summary>
        /// Adds the "FlutterPolicy" CORS policy, which allows the front-end app to call the API with cookies.
        /// </summary>
        /// <param name="services">The service collection to register the policy with.</param>
        /// <returns>The same service collection, to allow call chaining.</returns>
        public static IServiceCollection AddCorsPolicy(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("FlutterPolicy", policy =>
                {
                    // Local development origins only; production origins must be added before deployment.
                    policy
                        .WithOrigins(
                            "http://localhost:52563",
                            "http://localhost:5000",
                            "http://localhost:3000",
                            "http://localhost:5173")
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
                });
            });

            return services;
        }



        /// <summary>
        /// Adds cookie authentication and the "standard" and "admin" authorization policies.
        /// </summary>
        /// <remarks>
        /// The login expires after 20 minutes of inactivity. The policies match the "user_type" claim exactly,
        /// so an admin does not satisfy the "standard" policy.
        /// </remarks>
        /// <param name="services">The service collection to register the services with.</param>
        /// <returns>The same service collection, to allow call chaining.</returns>
        public static IServiceCollection AddCookieAuth(this IServiceCollection services)
        {
            services.AddAuthentication(AuthScheme)
                .AddCookie(AuthScheme, options =>
                {
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
                    options.SlidingExpiration = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                    options.Cookie.SameSite = SameSiteMode.Lax;
                });

            services.AddAuthorization(options =>
            {
                options.AddPolicy("standard", pb =>
                {
                    pb.RequireAuthenticatedUser()
                      .AddAuthenticationSchemes(AuthScheme)
                      .RequireClaim("user_type", "standard");
                });

                options.AddPolicy("admin", pb =>
                {
                    pb.RequireAuthenticatedUser()
                      .AddAuthenticationSchemes(AuthScheme)
                      .RequireClaim("user_type", "admin");
                });
            });

            return services;
        }
    }
}