using Dominio.Entities;
using Dominio.Interfaces;
using Dominio.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Apresentacao.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IAuthService _authService;

        public UsuariosController(IUsuarioRepository usuarioRepository, IAuthService authService)
        {
            _usuarioRepository = usuarioRepository;
            _authService = authService;
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<IEnumerable<UsuarioListResponse>>> GetAll()
        {
            var usuarios = await _usuarioRepository.GetAllAsync();
            var response = usuarios.Select(u => new UsuarioListResponse
            {
                Id = u.Id,
                Nome = u.Nome,
                Email = u.Email,
                Perfil = u.Perfil,
                Ativo = u.Ativo,
                UltimoLogin = u.UltimoLogin
            });
            return Ok(response);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<UsuarioListResponse>> GetById(int id)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);
            if (usuario == null)
                return NotFound();

            return Ok(new UsuarioListResponse
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Perfil = usuario.Perfil,
                Ativo = usuario.Ativo,
                UltimoLogin = usuario.UltimoLogin
            });
        }

        [HttpGet("me")]
        public async Task<ActionResult<UsuarioListResponse>> GetMe()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized();

            var usuario = await _usuarioRepository.GetByIdAsync(userId);
            if (usuario == null)
                return NotFound();

            return Ok(new UsuarioListResponse
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Perfil = usuario.Perfil,
                Ativo = usuario.Ativo,
                UltimoLogin = usuario.UltimoLogin
            });
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<UsuarioListResponse>> Create([FromBody] CreateUsuarioRequest request)
        {
            var emailExistente = await _usuarioRepository.GetByEmailAsync(request.Email);
            if (emailExistente != null)
                return BadRequest(new { message = "Já existe um usuário com este e-mail." });

            var senhaHash = await _authService.HashPasswordAsync(request.Senha);

            var usuario = new Usuario
            {
                Nome = request.Nome,
                Email = request.Email,
                SenhaHash = senhaHash,
                Perfil = request.Perfil,
                Ativo = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _usuarioRepository.AddAsync(usuario);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, new UsuarioListResponse
            {
                Id = result.Id,
                Nome = result.Nome,
                Email = result.Email,
                Perfil = result.Perfil,
                Ativo = result.Ativo
            });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<UsuarioListResponse>> Update(int id, [FromBody] UpdateUsuarioRequest request)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);
            if (usuario == null)
                return NotFound();

            usuario.Nome = request.Nome;
            usuario.Perfil = request.Perfil;
            usuario.Ativo = request.Ativo;
            usuario.UpdatedAt = DateTime.UtcNow;

            if (!string.IsNullOrWhiteSpace(request.NovaSenha))
                usuario.SenhaHash = await _authService.HashPasswordAsync(request.NovaSenha);

            var result = await _usuarioRepository.UpdateAsync(usuario);
            return Ok(new UsuarioListResponse
            {
                Id = result.Id,
                Nome = result.Nome,
                Email = result.Email,
                Perfil = result.Perfil,
                Ativo = result.Ativo
            });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult> Delete(int id)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out var userId) && userId == id)
                return BadRequest(new { message = "Você não pode deletar seu próprio usuário." });

            var result = await _usuarioRepository.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }

    public class CreateUsuarioRequest
    {
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public PerfilUsuario Perfil { get; set; }
    }

    public class UpdateUsuarioRequest
    {
        public string Nome { get; set; } = string.Empty;
        public PerfilUsuario Perfil { get; set; }
        public bool Ativo { get; set; }
        public string? NovaSenha { get; set; }
    }

    public class UsuarioListResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public PerfilUsuario Perfil { get; set; }
        public bool Ativo { get; set; }
        public DateTime? UltimoLogin { get; set; }
    }
}
