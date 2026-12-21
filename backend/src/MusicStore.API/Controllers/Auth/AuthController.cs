
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MusicStore.Application.DTOS.Auth;
using MusicStore.Application.Interface.Auth.Services;
using MusicStore.Application.Interface.Users.Repository;

namespace MusicStore.API.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthServices _authService;
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        public AuthController(
            IAuthServices authService,
            IConfiguration configuration,
            IUserRepository userRepository)
        {
            _authService = authService;
            _configuration = configuration;
            _userRepository = userRepository;
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var userId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
                return NotFound();

            return Ok(new
            {
                user.FirstName,
                user.LastName,
                user.MobileNumber,
                Role = user.Role.ToString()
            });
        }

        private void SetAuthCookie(string token)
        {
            var expiryMinutes = Convert.ToInt32(
                _configuration["JwtSettings:ExpiryMinutes"]);

            Response.Cookies.Append("accessToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTimeOffset.UtcNow.AddMinutes(expiryMinutes)
            });
        }

        [HttpPost("request-otp")]
        public async Task<IActionResult> RequestOtp(RequestOtpDto dto)
        {
            await _authService.RequestOtpAsync(dto);

            return Ok(new
            {
                message = "OTP requested successfully."
            });
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp(VerifyOtpDto dto)
        {
            var verificationToken = await _authService.VerifyOtpAsync(dto);

            return Ok(new
            {
                verificationToken
            });
        }

        [HttpPost("complete-registration")]
        public async Task<IActionResult> CompleteRegistration(
            CompleteRegistrationDto dto)
        {
            var token = await _authService.CompleteRegistrationAsync(dto);

            SetAuthCookie(token);

            return Ok(new
            {
                message = "Registration completed successfully."
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await _authService.LoginAsync(dto);

            SetAuthCookie(token);

            return Ok(new
            {
                message = "Login successful."
            });
        }


        [HttpPost("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("accessToken", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None
            });

            return Ok(new
            {
                message = "Logout successful."
            });
        }


        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            await _authService.ForgotPasswordAsync(dto);

            return Ok(new
            {
                message = "If the account exists, a recovery code has been sent."
            });
        }

        [HttpPost("verify-forgot-password")]
        public async Task<IActionResult> VerifyForgotPassword(VerifyForgotPasswordDto dto)
        {
            var resetToken = await _authService.VerifyForgotPasswordAsync(dto);

            return Ok(new
            {
                resetToken
            });
        }


        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            await _authService.ResetPasswordAsync(dto);

            return Ok(new
            {
                message = "Password has been reset successfully."
            });
        }
    }
}
