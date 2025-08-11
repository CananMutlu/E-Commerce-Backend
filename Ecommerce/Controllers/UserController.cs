using Domain;
using Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtService _jwt;
        private readonly ApplicationDbContext _db;

        public UserController(IUserService userService, IJwtService jwt, ApplicationDbContext db)
        {
            _userService = userService;
            _jwt = jwt;
            _db = db;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] UserRegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(ApiResponse<string>.FailResponse("Tüm alanlar doldurulmalıdır."));

            var email = dto.Email.Trim().ToLowerInvariant();

            var result = _userService.Register(dto.Name.Trim(), email, dto.Password);
            if (!result.Success)
                return BadRequest(ApiResponse<string>.FailResponse(result.Message));

            return Ok(ApiResponse<UserDto>.SuccessResponse(
                new UserDto { Name = dto.Name.Trim(), Email = email },
                "Kayıt başarılı."));
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(ApiResponse<string>.FailResponse("Email ve şifre boş olamaz."));

            var email = dto.Email.Trim().ToLowerInvariant();
            var user = _userService.Login(email, dto.Password);

            if (user == null)
                return Unauthorized(ApiResponse<string>.FailResponse("Email ya da şifre hatalı."));

            var access = _jwt.CreateAccessToken(user);
            var (refresh, refreshExp) = _jwt.CreateRefreshToken();

            user.RefreshToken = refresh;
            user.RefreshTokenExpires = refreshExp;
            _db.SaveChanges();

            var payload = new AuthResponseDto
            {
                Name = user.Name,
                Email = user.Email,
                Token = access,
                RefreshToken = refresh,
                RefreshTokenExpires = refreshExp
            };

            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(payload, "Giriş başarılı."));
        }

        [HttpPost("refresh")]
        public IActionResult Refresh([FromBody] RefreshRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.RefreshToken))
                return BadRequest(ApiResponse<string>.FailResponse("Email ve refresh token zorunludur."));

            var email = req.Email.Trim().ToLowerInvariant();
            var user = _db.Users.FirstOrDefault(u => u.Email.ToLower() == email);
            if (user == null)
                return Unauthorized(ApiResponse<string>.FailResponse("Kullanıcı bulunamadı."));

            if (user.RefreshToken != req.RefreshToken || user.RefreshTokenExpires is null ||
                user.RefreshTokenExpires < DateTime.UtcNow)
                return Unauthorized(ApiResponse<string>.FailResponse("Geçersiz veya süresi dolmuş refresh token."));

            var newAccess = _jwt.CreateAccessToken(user);
            var (newRefresh, newRefreshExp) = _jwt.CreateRefreshToken(); // istersen aynı refresh’i koru

            user.RefreshToken = newRefresh;
            user.RefreshTokenExpires = newRefreshExp;
            _db.SaveChanges();

            var payload = new AuthResponseDto
            {
                Name = user.Name,
                Email = user.Email,
                Token = newAccess,
                RefreshToken = newRefresh,
                RefreshTokenExpires = newRefreshExp
            };

            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(payload, "Token yenilendi."));
        }
    }
}