using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StarWarsMoviesManagement.Application.DTOs;
using StarWarsMoviesManagement.Application.UseCases;

namespace StarWarsMoviesManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Todos los endpoints requieren autenticación
    public class MoviesController : ControllerBase
    {
        private readonly MovieUseCase _movieUseCase;

        public MoviesController(MovieUseCase movieUseCase)
        {
            _movieUseCase = movieUseCase;
        }

        [HttpGet]
        [AllowAnonymous] // Este endpoint es público
        public async Task<IActionResult> GetAll()
        {
            var movies = await _movieUseCase.GetAllMoviesAsync();
            return Ok(movies);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "User,Admin")] // Solo usuarios regulares y admin
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var movie = await _movieUseCase.GetMovieByIdAsync(id);
                if (movie == null)
                    return NotFound();
                return Ok(movie);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] MovieRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var movie = await _movieUseCase.CreateMovieAsync(request, userId);
                return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] MovieRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var movie = await _movieUseCase.UpdateMovieAsync(id, request, userId);
                return Ok(movie);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                await _movieUseCase.DeleteMovieAsync(id, userId);
                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPost("sync-swapi")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SyncFromSwapi()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                await _movieUseCase.SyncMoviesFromSwapiAsync(userId);
                return Ok(new { message = "Sincronización completada exitosamente" });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
