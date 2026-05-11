using InterviewManagment.API.Clients.Hashers;
using InterviewManagment.API.Clients.Hashers.Abstractions;

namespace InterviewManagment.API.Clients
{
    public static class HashInjection
    {
        public static IServiceCollection AddHashes(this
            IServiceCollection services)
        {
            services.AddScoped<IPasswordHasher, IdentityPasswordHasher>();
            return services;
        }
    }
}
