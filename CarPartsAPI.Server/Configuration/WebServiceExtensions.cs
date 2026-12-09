using Microsoft.Extensions.Options;

namespace CarPartsAPI.Server.Configuration
{
    internal static class WebServiceExtensions
    {


        public static IServiceCollection AddCorsPolicy(this IServiceCollection services)
        {
            services.AddCors(options =>
              {
                  options.AddPolicy("FlutterPolicy", policy =>
                  {
                      policy
                          // Tillader requests fra vores Flutter-applikation.
                          .WithOrigins(
                                "http://localhost:52563",
                                "http://localhost:5000",
                                "http://localhost:3000",
                                "http://localhost:5173"
                          )

                          // Tillader forskellige HTTP-metoder, såsom GET og POST.
                          .AllowAnyMethod()

                          // Tillader de nødvendige HTTP-headers.
                          .AllowAnyHeader()
                          .AllowCredentials();
                  });
              });
            return services;
        }

        private const String AuthScheme = "token";

        public static IServiceCollection AddCookieAuth(this IServiceCollection services)
        {
            services.AddAuthentication("token")
    .AddCookie("token", options =>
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
