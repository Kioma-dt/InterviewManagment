using InterviewManagment.API.Clients.Factories.Abstractions;
using InterviewManagment.API.Clients.Hashers.Abstractions;
using InterviewManagment.API.Clients.Repositories.Abstractions;
using InterviewManagment.Models.InterviewTaskFilters;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace InterviewManagment.API.Controllers
{
    public class UsersController(IUserRepository usersRepository,
        IUsersFactory usersFactory,
        IConfiguration config,
        IPasswordHasher hasher)
    {
        private readonly IUserRepository _usersRepository = usersRepository;
        private readonly IUsersFactory _usersFactory = usersFactory;
        private readonly IConfiguration _config = config;
        private readonly IPasswordHasher _passwordHasher = hasher;

        public async Task<UserResponse> Register(UserRegisterRequest request)
        {
            var dbUser = await _usersRepository.GetByName(request.Name);

            if (dbUser is not null)
            {
                throw new ArgumentException($"User With Name {request.Name} already exists");
            }

            var user = _usersFactory.CreateUser(request.Name,
                request.Password,
                request.Role);

            await _usersRepository.Add(user);

            return new UserResponse(user.Id,
                user.Name,
                user.Role.ToString());

        }
        
        public async Task<UserTokenResponse> Login(UserLoginRequest request)
        {
            var user = await _usersRepository.GetByName(request.Name);

            if (user is null)
            {
                throw new ArgumentException($"No User With Name {request.Name}");
            }

            var passHash = _passwordHasher.Hash(request.Password);
            if (!_passwordHasher.Verify(
                 user.PasswordHash ?? String.Empty,
                 request.Password))
            {
                throw new ArgumentException("Wrong Password");
            }
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Role, user.Role.ToString().ToLower()),
                new Claim(ClaimTypes.Name, user.Name ?? String.Empty)
            };

            var authOptions = _config.GetSection("Authentication");
            var key = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(
                                _config.GetValue<string>("TOKEN_KEY")
                                ?? String.Empty
                                ));

            var jwt = new JwtSecurityToken(
                issuer: authOptions["Issuer"],
                audience: authOptions["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.Add(new TimeSpan(authOptions.GetValue<int>("EnsiresAfterMinutes"))),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
            var encodedJwt = new JwtSecurityTokenHandler().WriteToken(jwt);

            return new(user.Id, encodedJwt, user.Name ?? String.Empty, user.Role.ToString());
        }

    }
}
