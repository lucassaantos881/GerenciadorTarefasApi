using GerenciadorTarefasApi.Pagination;
using GerenciadorTarefasCore.DTO_s;
using GerenciadorTarefasCore.DTO_s.AuthDTO_s;
using GerenciadorTarefasCore.Models;

namespace GerenciadorTarefasApi.Services
{
    public interface IUsuarioService
    {
        Task<UsuarioDto> AdicionarUsuarioAsync(UsuarioDto usuario);
        Task<bool> AtualizarUsuarioAsync(string id, UsuarioDto usuario);
        Task<bool> DeletarUsuarioAsync(string id);
        Task<UsuarioDto> ObterUsuarioPorIdAsync(string id);
        Task<IEnumerable<UsuarioDto>> ObterTodosUsuariosAsync();
        Task<IEnumerable<UsuarioDto>> ObterUsuariosPaginadoAsync(GerenciadorParameter parameter);
        Task RegistrarUsuarioAsync(RegistroUsuarioDto registroDTO);
        Task<TokenRespostaDto> LoginAsync(LoginUsuarioDto loginDTO);
        Task<TokenRespostaDto> RefreshTokenAsync(TokenRespostaDto tokenDto);
        Task RevokeAsync(string usuario);

    }
}
