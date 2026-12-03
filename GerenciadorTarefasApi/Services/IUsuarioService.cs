using GerenciadorTarefasCore.DTO_s;
using GerenciadorTarefasCore.Models;
using GerenciadorTarefasApi.Pagination;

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
    }
}
