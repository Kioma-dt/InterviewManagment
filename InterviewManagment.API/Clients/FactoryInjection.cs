using InterviewManagment.API.Clients.Factories;
using InterviewManagment.API.Clients.Factories.Abstractions;

namespace InterviewManagment.API.Clients
{
    public static class FactoryInjection
    {
        public static IServiceCollection AddFactories(this
            IServiceCollection services)
        {
            services.AddScoped<IUserCreator, AdminCreator>();
            services.AddScoped<IUserCreator, DefaultUserCreator>();
            services.AddScoped<IUserCreator, CandidateCreator>();
            services.AddScoped<IUserCreator, InterviewerCreator>();
            services.AddScoped<IUsersFactory, UsersFactory>();
            return services;
        }
    }
}
