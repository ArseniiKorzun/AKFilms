using Cinema.Business.Services;
using Cinema.Business.Subscriptions;
using MediatR;
using Cinema.DataAccess;
using Microsoft.Extensions.DependencyInjection;

namespace Cinema.Business
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusiness(this IServiceCollection services, string connectionString)
        {
            services.AddDataAccess(connectionString);
            services.AddTransient<IdentityAuthService>();
            services.AddTransient<IdentitySeeder>();
            services.AddTransient<MovieService>();
            services.AddTransient<MovieCommentService>();
            services.AddTransient<MovieSessionService>();
            services.AddTransient<MovieSuggestionService>();
            services.AddTransient<RefreshTokenService>();
            services.AddHttpClient<TmdbClient>(client => client.BaseAddress = new Uri("https://api.themoviedb.org/3/"));
            services.AddTransient<MovieImportService>();
            services.AddTransient<SubscriptionAccessService>();
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(SubscribeCommand).Assembly));
            return services;
        }
    }
}
