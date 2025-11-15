using StarWarsMoviesManagement.Domain.Entities;

namespace StarWarsMoviesManagement.Domain.Ports
{
    public interface IMovieRepository
    {
        Task<IEnumerable<Movie>> GetAllAsync();
        Task<Movie?> GetByIdAsync(int id);
        Task AddAsync(Movie movie);
        Task UpdateAsync(Movie movie);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task AddRangeAsync(IEnumerable<Movie> movies);
    }
}