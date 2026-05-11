namespace InterviewManagment.API.Clients.Factories.Abstractions
{
    public interface IUsersFactory
    {
        User CreateUser(string name, string password, string role);

        User CreateUser(string name, string password, UserRole role);
    }
}
