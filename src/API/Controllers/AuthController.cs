using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly TokenProvider _tokenProvider;
        private readonly IUnitOfWork _unitOfWork;

        public AuthController(TokenProvider tokenProvider, IUnitOfWork unitOfWork)
        {
            _tokenProvider = tokenProvider;
            _unitOfWork = unitOfWork;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (dto.Username != "admin" || dto.Password != "Password123!")
                return Unauthorized(new { message = "Invalid credentials. Use admin / Password123!" });

            var accessToken = _tokenProvider.GenerateJwtToken(dto.Username);

            var refreshToken = new RefreshToken
            {
                Token = Guid.NewGuid().ToString(),
                JwtId = Guid.NewGuid().ToString(),
                UserIdentifier = dto.Username,
                CreatedOn = DateTime.UtcNow,
                ExpiresOn = DateTime.UtcNow.AddDays(7),
                IsUsed = false,
                IsRevoked = false
            };

            await _unitOfWork.RefreshTokens.AddAsync(refreshToken);
            await _unitOfWork.CompleteAsync();

            return Ok(new TokenResponseDto(accessToken, refreshToken.Token, DateTime.UtcNow.AddMinutes(60)));
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequestDto dto)
        {
            var tokens = await _unitOfWork.RefreshTokens.FindAsync(t => t.Token == dto.RefreshToken);
            var targetToken = tokens.FirstOrDefault();

            if (targetToken == null || !targetToken.IsActive)
                return Unauthorized(new { message = "Invalid, expired, or revoked refresh token." });

            // ENFORCE ROTATION: Invalidate the old token on consumption
            targetToken.IsUsed = true;
            _unitOfWork.RefreshTokens.Update(targetToken);

            var newAccessToken = _tokenProvider.GenerateJwtToken(targetToken.UserIdentifier);
            var newRefreshToken = new RefreshToken
            {
                Token = Guid.NewGuid().ToString(),
                JwtId = Guid.NewGuid().ToString(),
                UserIdentifier = targetToken.UserIdentifier,
                CreatedOn = DateTime.UtcNow,
                ExpiresOn = DateTime.UtcNow.AddDays(7)
            };

            await _unitOfWork.RefreshTokens.AddAsync(newRefreshToken);
            await _unitOfWork.CompleteAsync();

            return Ok(new TokenResponseDto(newAccessToken, newRefreshToken.Token, DateTime.UtcNow.AddMinutes(60)));
        }
    }
}
