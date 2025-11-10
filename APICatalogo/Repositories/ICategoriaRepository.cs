using APICatalogo.Models;
using Microsoft.Identity.Client;

namespace APICatalogo.Repositories
{
    public interface ICategoriaRepository
    {
        Task<IEnumerable<Categoria>> GetAsync();
        Task<Categoria> GetAsync(int id);
        Task<IEnumerable<Categoria>> GetCategoriaProdutoAsync();
        Categoria Create(Categoria categoria);
        Categoria Update(Categoria categoria);
        Categoria Delete(int id);
    }
}
