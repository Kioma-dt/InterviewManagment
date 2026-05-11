using InterviewManagment.API.Clients.Factories.Abstractions;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
namespace InterviewManagment.API.Clients.Factories
{
    public class UsersFactory : IUsersFactory
    {
        public User CreateUser(string name, string password, string role)
        {
            return CreateUser(name, password, role.ToUserRole());
        }

        public User CreateUser(string name, string password, UserRole role)
        {
            var passHasher = new PasswordHasher<string>();

            if (role == UserRole.Candidate)
            {
                return new Candidate(name, MyPassHasher.HashPassword(password));
            }
            else if (role == UserRole.Interviwer)
            {
                return new Interviewer(name, MyPassHasher.HashPassword(password));
            }

            return new User(name, MyPassHasher.HashPassword(password), role);
        }
    }
}
