using StarWarsMoviesManagement.Domain.Entities;
using StarWarsMoviesManagement.Domain.Ports;
using StarWarsMoviesManagement.Application.DTOs;

namespace StarWarsMoviesManagement.Application.UseCases
{
    public class MovieUseCase
    {
        private readonly IMovieRepository _movieRepository;
        private readonly ISwapiService _swapiService;
        private readonly IUserRepository _userRepository;

        public MovieUseCase(IMovieRepository movieRepository, ISwapiService swapiService, IUserRepository userRepository)
        {
            _movieRepository = movieRepository;
            _swapiService = swapiService;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<MovieResponse>> GetAllMoviesAsync()
        {
            var movies = await _movieRepository.GetAllAsync();
            return movies.Select(m => MapToResponse(m));
        }

        public async Task<MovieResponse?> GetMovieByIdAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            return movie == null ? null : MapToResponse(movie);
        }

        public async Task<MovieResponse> CreateMovieAsync(MovieRequest request, int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || user.Role != "Admin")
                throw new UnauthorizedAccessException("Solo administradores pueden crear películas");

            var movie = new Movie
            {
                Title = request.Title,
                Director = request.Director,
                Producer = request.Producer,
                ReleaseDate = request.ReleaseDate,
                OpeningCrawl = request.OpeningCrawl,
                IsFromSwapi = false
            };

            await _movieRepository.AddAsync(movie);
            return MapToResponse(movie);
        }

        public async Task<MovieResponse> UpdateMovieAsync(int id, MovieRequest request, int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || user.Role != "Admin")
                throw new UnauthorizedAccessException("Solo administradores pueden actualizar películas");

            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie == null)
                throw new KeyNotFoundException("Película no encontrada");

            movie.Title = request.Title;
            movie.Director = request.Director;
            movie.Producer = request.Producer;
            movie.ReleaseDate = request.ReleaseDate;
            movie.OpeningCrawl = request.OpeningCrawl;

            await _movieRepository.UpdateAsync(movie);
            return MapToResponse(movie);
        }

        public async Task DeleteMovieAsync(int id, int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || user.Role != "Admin")
                throw new UnauthorizedAccessException("Solo administradores pueden eliminar películas");

            if (!await _movieRepository.ExistsAsync(id))
                throw new KeyNotFoundException("Película no encontrada");

            await _movieRepository.DeleteAsync(id);
        }

        public async Task SyncMoviesFromSwapiAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || user.Role != "Admin")
                throw new UnauthorizedAccessException("Solo administradores pueden sincronizar");

            var swapiMovies = await _swapiService.GetMoviesFromSwapiAsync();
            await _movieRepository.AddRangeAsync(swapiMovies);
        }

        private MovieResponse MapToResponse(Movie movie)
        {
            return new MovieResponse
            {
                Id = movie.Id,
                Title = movie.Title,
                Director = movie.Director,
                Producer = movie.Producer,
                ReleaseDate = movie.ReleaseDate,
                OpeningCrawl = movie.OpeningCrawl,
                IsFromSwapi = movie.IsFromSwapi
            };
        }
    }
}