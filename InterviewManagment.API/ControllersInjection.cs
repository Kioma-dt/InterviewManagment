using InterviewManagment.API.Clients.Repositories;
using InterviewManagment.API.Controllers;

namespace InterviewManagment.API
{
    public static class ControllersInjection
    {
        public static IServiceCollection AddMyControllers(this
            IServiceCollection services)
        {
            services.AddScoped<AvailabilitySlotsController>();
            services.AddScoped<InterviewTasksController>();
            services.AddScoped<SessionsController>();
            services.AddScoped<UsersController>();
            return services;
        }
    }
}
