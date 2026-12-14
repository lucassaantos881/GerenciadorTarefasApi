namespace GerenciadorTarefasApi.Services
{
    public interface IRoleService
    {
        public Task CreateAsync(string nomeRole);

        public Task AtribuirRoleAsync(string nomeUsuario, string nomeRole);
    }
}
