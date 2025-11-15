using StarWarsMoviesManagement.Domain.Entities;

namespace StarWarsMoviesManagement.Domain.Ports
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}