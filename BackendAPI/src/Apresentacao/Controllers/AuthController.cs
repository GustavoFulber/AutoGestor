using Dominio.Entities;
using Dominio.Interfaces;
using Dominio.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

namespace Apresentacao.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IAuthService _authService;
        private readonly IRecuperacaoSenhaRepository _recuperacaoSenhaRepository;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IUsuarioRepository usuarioRepository,
            IAuthService authService,
            IRecuperacaoSenhaRepository recuperacaoSenhaRepository,
            ILogger<AuthController> logger)
        {
            _usuarioRepository = usuarioRepository;
            _authService = authService;
            _recuperacaoSenhaRepository = recuperacaoSenhaRepository;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            try
            {
                var usuario = await _usuarioRepository.GetByEmailAsync(request.Email);

                if (usuario == null || !usuario.Ativo)
                    return Unauthorized(new { message = "Email ou senha inválidos" });

                var passwordValid = await _authService.VerifyPasswordAsync(request.Senha, usuario.SenhaHash);
                if (!passwordValid)
                    return Unauthorized(new { message = "Email ou senha inválidos" });

                var token = await _authService.GenerateTokenAsync(usuario);
                await _usuarioRepository.AtualizarUltimoLoginAsync(usuario.Id);

                return Ok(new LoginResponse
                {
                    Token = token,
                    Usuario = new UsuarioResponse
                    {
                        Id = usuario.Id,
                        Nome = usuario.Nome,
                        Email = usuario.Email,
                        Perfil = usuario.Perfil,
                        Ativo = usuario.Ativo,
                        UltimoLogin = DateTime.UtcNow
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro no login para {Email}", request.Email);
                return StatusCode(500, new { message = "Erro interno no servidor" });
            }
        }

        [HttpPost("refresh")]
        public async Task<ActionResult<UsuarioResponse>> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            try
            {
                var usuario = await _authService.ValidateTokenAsync(request.Token);
                if (usuario == null)
                    return Unauthorized(new { message = "Token inválido" });

                var usuarioCompleto = await _usuarioRepository.GetByIdAsync(usuario.Id);
                if (usuarioCompleto == null || !usuarioCompleto.Ativo)
                    return Unauthorized(new { message = "Usuário não encontrado ou inativo" });

                var newToken = await _authService.GenerateTokenAsync(usuarioCompleto);

                return Ok(new LoginResponse
                {
                    Token = newToken,
                    Usuario = new UsuarioResponse
                    {
                        Id = usuarioCompleto.Id,
                        Nome = usuarioCompleto.Nome,
                        Email = usuarioCompleto.Email,
                        Perfil = usuarioCompleto.Perfil,
                        Ativo = usuarioCompleto.Ativo,
                        UltimoLogin = usuarioCompleto.UltimoLogin
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro no refresh token");
                return StatusCode(500, new { message = "Erro interno no servidor" });
            }
        }

        [HttpPost("validate")]
        public async Task<ActionResult<UsuarioResponse>> ValidateToken([FromBody] ValidateTokenRequest request)
        {
            try
            {
                var usuario = await _authService.ValidateTokenAsync(request.Token);
                if (usuario == null)
                    return Unauthorized(new { message = "Token inválido" });

                return Ok(new UsuarioResponse
                {
                    Id = usuario.Id,
                    Nome = usuario.Nome,
                    Email = usuario.Email,
                    Perfil = usuario.Perfil,
                    Ativo = usuario.Ativo,
                    UltimoLogin = usuario.UltimoLogin
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro na validação de token");
                return StatusCode(500, new { message = "Erro interno no servidor" });
            }
        }

        [HttpPost("recuperar-senha")]
        public async Task<ActionResult> RecuperarSenha([FromBody] RecuperarSenhaRequest request)
        {
            try
            {
                var usuario = await _usuarioRepository.GetByEmailAsync(request.Email);

                if (usuario != null && usuario.Ativo)
                {
                    await _recuperacaoSenhaRepository.InvalidarTokensDoUsuarioAsync(usuario.Id);

                    var tokenBruto = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
                    var tokenHash = Convert.ToBase64String(
                        System.Security.Cryptography.SHA256.HashData(
                            System.Text.Encoding.UTF8.GetBytes(tokenBruto)));

                    var recuperacao = new RecuperacaoSenha
                    {
                        UsuarioId = usuario.Id,
                        TokenHash = tokenHash,
                        DataExpiracao = DateTime.UtcNow.AddHours(2),
                        CriadoEm = DateTime.UtcNow
                    };

                    await _recuperacaoSenhaRepository.AddAsync(recuperacao);

                    _logger.LogInformation(
                        "Token de recuperação para {Email}: {Token}",
                        request.Email,
                        tokenBruto);
                }

                return Ok(new { message = "Se o e-mail estiver cadastrado, você receberá as instruções em breve." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro na recuperação de senha para {Email}", request.Email);
                return Ok(new { message = "Se o e-mail estiver cadastrado, você receberá as instruções em breve." });
            }
        }

        [HttpPost("redefinir-senha")]
        public async Task<ActionResult> RedefinirSenha([FromBody] RedefinirSenhaRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Token) || string.IsNullOrWhiteSpace(request.NovaSenha))
                    return BadRequest(new { message = "Token e nova senha são obrigatórios." });

                if (request.NovaSenha.Length < 6)
                    return BadRequest(new { message = "A senha deve ter pelo menos 6 caracteres." });

                var tokenHash = Convert.ToBase64String(
                    System.Security.Cryptography.SHA256.HashData(
                        System.Text.Encoding.UTF8.GetBytes(request.Token)));

                var recuperacao = await _recuperacaoSenhaRepository.GetByTokenHashAsync(tokenHash);
                if (recuperacao == null)
                    return BadRequest(new { message = "Token inválido ou expirado." });

                var usuario = recuperacao.Usuario;
                usuario.SenhaHash = await _authService.HashPasswordAsync(request.NovaSenha);
                usuario.UpdatedAt = DateTime.UtcNow;
                await _usuarioRepository.UpdateAsync(usuario);

                await _recuperacaoSenhaRepository.MarcarComoUtilizadoAsync(recuperacao.Id);

                return Ok(new { message = "Senha redefinida com sucesso." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao redefinir senha");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpGet("validar-token-recuperacao")]
        public async Task<ActionResult> ValidarTokenRecuperacao([FromQuery] string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return BadRequest(new { valido = false });

            var tokenHash = Convert.ToBase64String(
                System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes(token)));

            var recuperacao = await _recuperacaoSenhaRepository.GetByTokenHashAsync(tokenHash);
            return Ok(new { valido = recuperacao != null });
        }
    }

    // DTOs
    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
    }

    public class RefreshTokenRequest
    {
        public string Token { get; set; } = string.Empty;
    }

    public class ValidateTokenRequest
    {
        public string Token { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public UsuarioResponse Usuario { get; set; } = new UsuarioResponse();
    }

    public class UsuarioResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public PerfilUsuario Perfil { get; set; }
        public bool Ativo { get; set; }
        public DateTime? UltimoLogin { get; set; }
    }

    public class RecuperarSenhaRequest
    {
        public string Email { get; set; } = string.Empty;
    }

    public class RedefinirSenhaRequest
    {
        public string Token { get; set; } = string.Empty;
        public string NovaSenha { get; set; } = string.Empty;
    }
}
