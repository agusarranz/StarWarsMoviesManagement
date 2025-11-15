using System.Net.Http.Json;
using StarWarsMoviesManagement.Domain.Entities;
using StarWarsMoviesManagement.Domain.Ports;

namespace StarWarsMoviesManagement.Infrastructure.Services
{
    public class SwapiService : ISwapiService
    {
        private readonly HttpClient _httpClient;

        public SwapiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://www.swapi.tech/api/");
        }

        public async Task<IEnumerable<Movie>> GetMoviesFromSwapiAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<SwapiResponse>("films/");

                if (response?.Result == null)
                    return Enumerable.Empty<Movie>();

                return response.Result.Select(film => new Movie
                {
                    Title = film.Properties.Title,
                    Director = film.Properties.Director,
                    Producer = film.Properties.Producer,
                    ReleaseDate = film.Properties.ReleaseDate,
                    OpeningCrawl = film.Properties.OpeningCrawl,
                    IsFromSwapi = true,
                    CreatedAt = DateTime.UtcNow
                });
            }
            catch
            {
                return Enumerable.Empty<Movie>();
            }
        }

        private class SwapiResponse
        {
            public string? Message { get; set; }
            public List<FilmResult>? Result { get; set; }
        }

        private class FilmResult
        {
            public FilmProperties Properties { get; set; } = new();
        }

        private class FilmProperties
        {
            public string Title { get; set; } = string.Empty;
            public string Director { get; set; } = string.Empty;
            public string Producer { get; set; } = string.Empty;
            public string ReleaseDate { get; set; } = string.Empty;
            public string OpeningCrawl { get; set; } = string.Empty;
        }
    }
}