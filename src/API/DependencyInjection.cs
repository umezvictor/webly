using Shared;
using System.Threading.RateLimiting;
using Webly.Infrastructure;

namespace Webly
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddRazorPages();

            services.AddCors(o => o.AddPolicy(Constants.CorsPolicy, builder =>
            {
                builder.WithOrigins("*").AllowAnyOrigin()
                                  .AllowAnyMethod()
                                  .AllowAnyHeader();
            }));
            services.AddHttpClient();
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();
            services.AddRateLimiter(options =>
            {
                //limit api calls that can be made from user's ip address
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.AddPolicy(Constants.RateLimitingPolicy, httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString(),
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 20,
                            Window = TimeSpan.FromMinutes(1),
                        }));
            });


            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            return services;
        }
    }
}
