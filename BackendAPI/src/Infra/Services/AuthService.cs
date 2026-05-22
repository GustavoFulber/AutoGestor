using Dominio.Entities;
using Dominio.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Infra.Services
{
    public class AuthService : IAuthService
    {
        private readonly string _secretKey;
        private readonly string _issuer;
        private readonly string _audience;

        public AuthService(IConfiguration configuration)
        {
            _secretKey = configuration["Jwt:SecretKey"] ?? "AutoGestorLocalDevelopmentSecretKey_ChangeMe_2026!";
            _issuer = configuration["Jwt:Issuer"] ?? "AutoGestorAPI";
            _audience = configuration["Jwt:Audience"] ?? "AutoGestorApp";
        }

        public async Task<string> GenerateTokenAsync(Usuario usuario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_secretKey);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim("Perfil", usuario.Perfil.ToString()),
                new Claim(ClaimTypes.Role, usuario.Perfil.ToString()),
                new Claim("Ativo", usuario.Ativo.ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(5),
                Issuer = _issuer,
                Audience = _audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return await Task.FromResult(tokenHandler.WriteToken(token));
        }

        public async Task<Usuario?> ValidateTokenAsync(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_secretKey);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _issuer,
                    ValidateAudience = true,
                    ValidAudience = _audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);

                var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
                var perfilClaim = principal.FindFirst("Perfil");
                var ativoClaim = principal.FindFirst("Ativo");

                if (userIdClaim == null || perfilClaim == null || ativoClaim == null)
                    return null;

                if (!bool.TryParse(ativoClaim.Value, out bool ativo) || !ativo)
                    return null;

                if (!int.TryParse(userIdClaim.Value, out int userId))
                    return null;

                if (!Enum.TryParse<PerfilUsuario>(perfilClaim.Value, out var perfil))
                    return null;

                // Aqui você normalmente buscaria o usuário no banco de dados
                // Por enquanto, retornamos um usuário básico com as informações do token
                return new Usuario
                {
                    Id = userId,
                    Nome = principal.FindFirst(ClaimTypes.Name)?.Value ?? "",
                    Email = principal.FindFirst(ClaimTypes.Email)?.Value ?? "",
                    Perfil = perfil,
                    Ativo = ativo
                };
            }
            catch
            {
                return null;
            }
        }

        public async Task<string> HashPasswordAsync(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return await Task.FromResult(Convert.ToBase64String(hashedBytes));
        }

        public async Task<bool> VerifyPasswordAsync(string password, string hash)
        {
            var hashedPassword = await HashPasswordAsync(password);
            return await Task.FromResult(hashedPassword == hash);
        }
    }
}
