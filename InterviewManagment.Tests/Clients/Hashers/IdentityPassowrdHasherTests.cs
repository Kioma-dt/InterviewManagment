using FluentAssertions;
using InterviewManagment.API.Clients.Hashers;
using Xunit;


namespace InterviewManagment.Tests.Clients.Hashers
{

    public class IdentityPasswordHasherTests
    {
        private readonly IdentityPasswordHasher _hasher = new();

        [Fact]
        public void Hash_ShouldReturnNonEmptyHash()
        {
            var password = "MyStrongPassword123";

            var hash = _hasher.Hash(password);

            hash.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public void Hash_SamePassword_ShouldGenerateDifferentHashes()
        {
            var password = "MyStrongPassword123";

            var hash1 = _hasher.Hash(password);
            var hash2 = _hasher.Hash(password);

            hash1.Should().NotBe(hash2);
        }

        [Fact]
        public void Verify_CorrectPassword_ShouldReturnTrue()
        {
            var password = "MyStrongPassword123";

            var hash = _hasher.Hash(password);

            var result = _hasher.Verify(hash, password);

            result.Should().BeTrue();
        }

        [Fact]
        public void Verify_WrongPassword_ShouldReturnFalse()
        {
            var password = "MyStrongPassword123";

            var hash = _hasher.Hash(password);

            var result = _hasher.Verify(hash, "WrongPassword");

            result.Should().BeFalse();
        }

        [Fact]
        public void Verify_EmptyPassword_ShouldWorkCorrectly()
        {
            var password = string.Empty;

            var hash = _hasher.Hash(password);

            var result = _hasher.Verify(hash, password);

            result.Should().BeTrue();
        }
    }
}
