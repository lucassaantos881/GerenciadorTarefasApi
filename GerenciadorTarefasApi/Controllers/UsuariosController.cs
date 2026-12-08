using GerenciadorTarefasApi.Pagination;
using GerenciadorTarefasApi.Services;
using GerenciadorTarefasCore.DTO_s;
using GerenciadorTarefasCore.DTO_s.AuthDTO_s;
using GerenciadorTarefasCore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace GerenciadorTarefasApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {

        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }   

        [HttpPost]
        public async Task <ActionResult> AdicionarUsuario([FromBody] UsuarioDto usuarioDto)
        {
            var usuarioCriado = await _usuarioService.AdicionarUsuarioAsync(usuarioDto);

            if(usuarioCriado == null)
            {
                return BadRequest("Erro ao criar usuário.");
            }

            return CreatedAtAction(nameof(ObterUsuarioPorId), new { id = usuarioCriado.Id}, usuarioCriado);
            
        }

        [HttpPost("registrar")]
        public async Task<ActionResult> RegistrarUsuario([FromBody] RegistroUsuarioDto registroDTO)
        {
            
               await _usuarioService.RegistrarUsuarioAsync(registroDTO);
               return Ok(new { Message = "Usuário registrado com sucesso." });
            
        }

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

        [Authorize]
        [HttpPost("revoke/{usuario}")]
        public async Task<ActionResult> Revoke(string usuario)
        {
            await _usuarioService.RevokeAsync(usuario);
            return Ok(new { Message = "Token revogado com sucesso." });
        }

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

        [HttpDelete("excluir-usuario/{id}")]
        public async Task <ActionResult> ExcluirUsuario(string id)
        {
            var deletado = await _usuarioService.DeletarUsuarioAsync(id);
            if (!deletado) { 

                return NotFound("Usuário não encontrado.");

            }
            return NoContent();
        }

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
