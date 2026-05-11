namespace InterviewManagment.API.Clients.Factories.Abstractions
{
    public interface IUserCreator
    {
        UserRole UserRole { get; }
        User Create(string name, string password);
    }
}
