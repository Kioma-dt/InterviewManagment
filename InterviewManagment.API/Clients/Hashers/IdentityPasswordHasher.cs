using InterviewManagment.API.Clients.Hashers.Abstractions;
using Microsoft.AspNetCore.Identity;

namespace InterviewManagment.API.Clients.Hashers
{
    public class IdentityPasswordHasher : IPasswordHasher
    {
        PasswordHasher<string> hasher = new();
        public string Hash(string password)
        {
            return hasher.HashPassword(null!, password);
        }

        public bool Verify(string hash, string password)
        {
            return hasher.VerifyHashedPassword(
                null!,
                hash,
                password)
                == PasswordVerificationResult.Success;
        }
    }
}
