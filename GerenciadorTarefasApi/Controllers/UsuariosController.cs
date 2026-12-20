using GerenciadorTarefasApi.Pagination;
using GerenciadorTarefasApi.Services;
using GerenciadorTarefasCore.DTO_s;
using GerenciadorTarefasCore.DTO_s.AuthDTO_s;
using GerenciadorTarefasCore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace GerenciadorTarefasApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {

        private readonly IUsuarioService _usuarioService;
        private readonly IRoleService _roleService;

        public UsuariosController(IUsuarioService usuarioService, IRoleService roleService)
        {
            _usuarioService = usuarioService;
            _roleService = roleService;
        }   

        [HttpPost]

        [Authorize(Roles = "Admin")]
        public async Task <ActionResult> AdicionarUsuario([FromBody] UsuarioDto usuarioDto)
        {
            var usuarioCriado = await _usuarioService.AdicionarUsuarioAsync(usuarioDto);

            if(usuarioCriado == null)
            {
                return BadRequest("Erro ao criar usuário.");
            }

            return CreatedAtAction(nameof(ObterUsuarioPorId), new { id = usuarioCriado.Id}, usuarioCriado);
            
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("registrar")]
        public async Task<ActionResult> RegistrarUsuario([FromBody] RegistroUsuarioDto registroDTO)
        {
            
               await _usuarioService.RegistrarUsuarioAsync(registroDTO);
               return Ok(new { Message = "Usuário registrado com sucesso." });
            
        }

        [EnableRateLimiting("login")]
        [HttpPost("login")]
        public async Task<ActionResult<TokenRespostaDto>> Login([FromBody] LoginUsuarioDto loginDTO)
        {
            var token = await _usuarioService.LoginAsync(loginDTO);

            if(token == null)
            {
                return Unauthorized("Credenciais inválidas.");
            }

            return Ok(token);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenRespostaDto>> RefreshToken([FromBody] TokenRespostaDto tokenDto)
        {
            var token = await _usuarioService.RefreshTokenAsync(tokenDto);

            if(token == null)
            {
                return Unauthorized("Token inválido ou expirado.");
            }

            return Ok(token);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("revoke/{usuario}")]
        public async Task<ActionResult> Revoke(string usuario)
        {
            await _usuarioService.RevokeAsync(usuario);
            return Ok(new { Message = "Token revogado com sucesso." });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("criar-role")]
        public async Task<ActionResult> CriarRole([FromQuery] string nomeRole)
        {
            await _roleService.CreateAsync(nomeRole);

            return Ok(new { Message = "Papel criado com sucesso." });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("atribuir-role")]
        public async Task<ActionResult> AtribuirRole([FromQuery] string nomeUsuario, string nomeRole)
        {
            await _roleService.AtribuirRoleAsync(nomeUsuario, nomeRole);
            return Ok(new { Message = "Papel atribuído com sucesso." });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("atualizar-usuario/{id}")]
        public async Task <ActionResult> AtualizarUsuario(string id, [FromBody] UsuarioDto usuarioDto)
        {
            if (usuarioDto == null)
            {
                return BadRequest("Dados do usuário inválidos.");
            }
           
            var atualizado = await _usuarioService.AtualizarUsuarioAsync(id, usuarioDto);

            if (!atualizado)
            {
                return NotFound("Usuário não encontrado.");
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("excluir-usuario/{id}")]
        public async Task <ActionResult> ExcluirUsuario(string id)
        {
            var deletado = await _usuarioService.DeletarUsuarioAsync(id);
            if (!deletado) { 

                return NotFound("Usuário não encontrado.");

            }
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("paginacao")]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios([FromQuery] GerenciadorParameter parameter)
        {
            var usuarios = await _usuarioService.ObterUsuariosPaginadoAsync(parameter);

            if (usuarios == null)
            {
                return NotFound("Usuários não encontrados");
            }

            return Ok(usuarios);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetTodosUsuarios()
        {
            var usuarios = await _usuarioService.ObterTodosUsuariosAsync();
            if (usuarios == null)
            {
                return NotFound("Usuários não encontrados");
            }
            return Ok(usuarios);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("obter-usuario/{id}")]
        public async Task <ActionResult<Usuario>> ObterUsuarioPorId(string id)
        {
            var usuario = await _usuarioService.ObterUsuarioPorIdAsync(id);

            if (usuario == null)
            {
                return NotFound("Usuário não encontrado.");
            }
            
            return Ok(usuario);
        }
    }
}
