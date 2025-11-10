using APICatalogo.Models;
using APICatalogo.Pagination;
using X.PagedList;

namespace APICatalogo.Repositories
{
    public interface IProdutoRepository
    {
        Task<IEnumerable<Produto>> GetAsync();
        Task<Produto> GetAsync(int id);
        Task<IEnumerable<Produto>> GetProdutosAsync(ProdutosParameters produtosParams);
        Task<IPagedList<Produto>> GetProdutosFiltroPrecoAsync(ProdutosFiltroPreco produtosFiltroParams);
     
        Produto Create(Produto produto);
        Produto Update(Produto produto);
        Produto Delete(int id);

    }
}