using StarWarsMoviesManagement.Domain.Entities;

namespace StarWarsMoviesManagement.Domain.Ports
{
    public interface ISwapiService
    {
        Task<IEnumerable<Movie>> GetMoviesFromSwapiAsync();
    }
}