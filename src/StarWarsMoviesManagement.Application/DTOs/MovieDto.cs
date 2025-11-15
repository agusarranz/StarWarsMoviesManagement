namespace StarWarsMoviesManagement.Application.DTOs
{
    public class MovieRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public string Producer { get; set; } = string.Empty;
        public string ReleaseDate { get; set; } = string.Empty;
        public string OpeningCrawl { get; set; } = string.Empty;
    }

    public class MovieResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public string Producer { get; set; } = string.Empty;
        public string ReleaseDate { get; set; } = string.Empty;
        public string OpeningCrawl { get; set; } = string.Empty;
        public bool IsFromSwapi { get; set; }
    }
}