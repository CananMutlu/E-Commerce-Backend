using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // DTOs/AuthResponseDto.cs
    public class AuthResponseDto
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Token { get; set; } = "";
        public string RefreshToken { get; set; } = "";
        public DateTime RefreshTokenExpires { get; set; }
    }
}
