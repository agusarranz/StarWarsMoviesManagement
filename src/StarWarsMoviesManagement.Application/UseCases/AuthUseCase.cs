using StarWarsMoviesManagement.Domain.Entities;
using StarWarsMoviesManagement.Domain.Ports;
using StarWarsMoviesManagement.Application.DTOs;

namespace StarWarsMoviesManagement.Application.UseCases
{
    public class AuthUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public AuthUseCase(IUserRepository userRepository, IPasswordHasher passwordHasher, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            if (await _userRepository.ExistsAsync(request.Username))
                throw new Exception("El usuario ya existe");

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = _passwordHasher.Hash(request.Password),
                Role = "User"
            };

            await _userRepository.AddAsync(user);

            var token = _tokenService.GenerateToken(user);
            return new AuthResponse { Token = token, Role = user.Role };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByUsernameAsync(request.Username);
            if (user == null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
                throw new Exception("Credenciales inválidas");

            var token = _tokenService.GenerateToken(user);
            return new AuthResponse { Token = token, Role = user.Role };
        }
    }
}