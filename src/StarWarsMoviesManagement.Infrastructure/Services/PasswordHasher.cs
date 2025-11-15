using Microsoft.AspNetCore.Identity;
using StarWarsMoviesManagement.Domain.Ports;

namespace StarWarsMoviesManagement.Infrastructure.Services
{
    public class PasswordHasher : IPasswordHasher
    {
        private readonly PasswordHasher<object> _passwordHasher = new();

        public string Hash(string password)
        {
            return _passwordHasher.HashPassword(null!, password);
        }

        public bool Verify(string password, string hash)
        {
            var result = _passwordHasher.VerifyHashedPassword(null!, hash, password);
            return result == PasswordVerificationResult.Success;
        }
    }
}