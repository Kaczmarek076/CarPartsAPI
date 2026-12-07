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
                          .WithOrigins("http://localhost:52563")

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
            services.AddAuthentication(AuthScheme).AddCookie(AuthScheme, Options =>
            {
                Options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
                Options.SlidingExpiration = true;
                Options.Cookie.HttpOnly = true;
                Options.Cookie.SameSite = SameSiteMode.Lax;
                Options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            });

            services.AddAuthorization(options =>
            {
                 options.AddPolicy("standard", pb =>
                 {
                     pb.RequireAuthenticatedUser()
                       .AddAuthenticationSchemes(AuthScheme)
                       .RequireClaim("user_type", "standard");
                 });

                 options.AddPolicy("admin_or_standard", pb =>
                 {
                     pb.RequireAuthenticatedUser()
                       .AddAuthenticationSchemes(AuthScheme)
                       .RequireClaim("user_type", "admin", "standard");
                 });

             
             });

            return services;
        }
    }
}
