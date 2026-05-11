using FluentAssertions;
using InterviewManagment.API.Clients.Factories;
using InterviewManagment.API.Clients.Factories.Abstractions;
using InterviewManagment.Models.Entities;
using Moq;
using Xunit;

using InterviewManagment.API.Clients.Hashers.Abstractions;

namespace InterviewManagment.Tests.Clients.Factories
{


    public class UsersFactoryTests
    {
        private readonly Mock<IPasswordHasher> _hasherMock;

        public UsersFactoryTests()
        {
            _hasherMock = new Mock<IPasswordHasher>();

            _hasherMock
                .Setup(x => x.Hash(It.IsAny<string>()))
                .Returns((string x) => $"hashed_{x}");
        }

        private UsersFactory CreateFactory()
        {
            var creators = new List<IUserCreator>
        {
            new CandidateCreator(_hasherMock.Object),
            new InterviewerCreator(_hasherMock.Object),
            new AdminCreator(_hasherMock.Object),
            new DefaultUserCreator(_hasherMock.Object)
        };

            return new UsersFactory(creators);
        }

        [Fact]
        public void CreateUser_CandidateRole_ShouldReturnCandidate()
        {
            var factory = CreateFactory();

            var user = factory.CreateUser(
                "Roman",
                "123",
                UserRole.Candidate);

            user.Should().BeOfType<Candidate>();

            user.Name.Should().Be("Roman");
            user.PasswordHash.Should().Be("hashed_123");
            user.Role.Should().Be(UserRole.Candidate);
        }

        [Fact]
        public void CreateUser_InterviewerRole_ShouldReturnInterviewer()
        {
            var factory = CreateFactory();

            var user = factory.CreateUser(
                "Roman",
                "123",
                UserRole.Interviwer);

            user.Should().BeOfType<Interviewer>();

            user.Name.Should().Be("Roman");
            user.PasswordHash.Should().Be("hashed_123");
            user.Role.Should().Be(UserRole.Interviwer);
        }

        [Fact]
        public void CreateUser_AdminRole_ShouldReturnAdminUser()
        {
            var factory = CreateFactory();

            var user = factory.CreateUser(
                "Admin",
                "123",
                UserRole.Admin);

            user.Should().NotBeNull();

            user.Role.Should().Be(UserRole.Admin);

            user.Should().NotBeOfType<Candidate>();
            user.Should().NotBeOfType<Interviewer>();
        }

        [Fact]
        public void CreateUser_UnknownRole_ShouldReturnDefaultUser()
        {
            var creators = new List<IUserCreator>
        {
            new DefaultUserCreator(_hasherMock.Object)
        };

            var factory = new UsersFactory(creators);

            var user = factory.CreateUser(
                "User",
                "123",
                UserRole.Admin);

            user.Should().NotBeNull();

            user.Role.Should().Be(UserRole.Default);
        }

        [Fact]
        public void CreateUser_NoMatchingRoleAndNoDefault_ShouldThrow()
        {
            var creators = new List<IUserCreator>();

            var factory = new UsersFactory(creators);

            Action act = () =>
                factory.CreateUser(
                    "Roman",
                    "123",
                    UserRole.Admin);

            act.Should().Throw<Exception>();
        }
    }
}
