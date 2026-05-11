using InterviewManagment.API.Clients.Repositories;
using InterviewManagment.API.Clients.Repositories.Abstractions;

namespace InterviewManagment.API.Clients
{
    public static class RepositoryInjection
    {
        public static IServiceCollection AddRepositories(this
            IServiceCollection services)
        {
            services.AddScoped<IAvailibilitySlotsRepository, AvailabilitySlotsRepository>();
            services.AddScoped<ICandidatesRepository, CandidatesRepository>();
            services.AddScoped<IInterviewersRepository, InterviwerRepository>();
            services.AddScoped<IInterviewTasksRepository, InterviewTasksRepository>();
            services.AddScoped<ISessionsRepository, SessionsRepository>();
            services.AddScoped<IUserRepository, UsersRepository>();
            return services;
        }
    }
}
