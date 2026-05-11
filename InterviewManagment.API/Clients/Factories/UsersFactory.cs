using InterviewManagment.API.Clients.Factories.Abstractions;
using InterviewManagment.API.Clients.Hashers.Abstractions;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
namespace InterviewManagment.API.Clients.Factories
{
    public class UsersFactory
        : IUsersFactory
    {
        private readonly Dictionary<UserRole, IUserCreator> _creators;
        public UsersFactory(IEnumerable<IUserCreator> creators)
        {
            _creators = creators.ToDictionary(x => x.UserRole);
        }

        public User CreateUser(string name, string password, string role)
        {
            return CreateUser(name, password, role.ToUserRole());
        }

        public User CreateUser(string name, string password, UserRole role)
        {
            if (_creators.TryGetValue(role, out IUserCreator creator)) 
            {
                return creator.Create(name, password);
            }

            if (_creators.TryGetValue(UserRole.Default, out IUserCreator defaultCreator))
            {
                return defaultCreator.Create(name, password);
            }

            throw new Exception("No Roles Provided");
        }
    }

    public class InterviewerCreator(IPasswordHasher hasher)
        : IUserCreator
    {
        public UserRole UserRole => UserRole.Interviewer;

        public User Create(string name, string password)
        {
            return new Interviewer(name, hasher.Hash(password));
        }
    }

    public class CandidateCreator(IPasswordHasher hasher)
        : IUserCreator
    {
        public UserRole UserRole => UserRole.Candidate;

        public User Create(string name, string password)
        {
            return new Candidate(name, hasher.Hash(password));
        }
    }

    public class DefaultUserCreator(IPasswordHasher hasher)
        : IUserCreator
    {
        public UserRole UserRole => UserRole.Default;

        public User Create(string name, string password)
        {
            return new User(name, hasher.Hash(password), UserRole);
        }
    }

    public class AdminCreator(IPasswordHasher hasher)
        : IUserCreator
    {
        public UserRole UserRole => UserRole.Admin;

        public User Create(string name, string password)
        {
            return new User(name, hasher.Hash(password), UserRole);
        }
    }
}
