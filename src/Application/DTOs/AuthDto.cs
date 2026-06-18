using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public record LoginDto(string Username, string Password);
    public record TokenResponseDto(string AccessToken, string RefreshToken, DateTime Expiration);
    public record RefreshRequestDto(string AccessToken, string RefreshToken);
}
