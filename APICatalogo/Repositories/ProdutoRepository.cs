using APICatalogo.Context;
using APICatalogo.Models;
using APICatalogo.Pagination;
using Microsoft.EntityFrameworkCore;
using X.PagedList;


namespace APICatalogo.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _context;
        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Produto>> GetAsync()
        {

            return await _context.Produtos.ToListAsync();
        }

        public async Task<Produto> GetAsync(int id)
        {
            return await _context.Produtos.FirstOrDefaultAsync(p => p.Id == id);
        }

        public Produto Create(Produto produto)
        {
            if (produto == null)
                throw new ArgumentNullException(nameof(produto));
            

            _context.Produtos.Add(produto);
            _context.SaveChanges();
            return produto;
        }

        public Produto Delete(int id)
        {
            var produto = _context.Produtos.Find(id);

            if (produto == null)
                throw new ArgumentNullException(nameof(produto));
            
            _context.Produtos.Remove(produto);
            _context.SaveChanges();
            return produto;

        }

        public Produto Update(Produto produto)
        {
            if (produto == null)
                throw new ArgumentNullException(nameof(produto));

            _context.Entry(produto).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            _context.SaveChanges();
            return produto;

        }

        public async Task<IEnumerable<Produto>> GetProdutosAsync(ProdutosParameters produtosParams)
        {
            var produtos = await GetAsync();

            var produtosOrdenados = produtos.OrderBy(p => p.Id).AsQueryable();

            var resultado = await produtosOrdenados.ToPagedListAsync(produtosParams.PageNumber, produtosParams.PageSize);
            return resultado;
        }

        public async Task<IPagedList<Produto>> GetProdutosFiltroPrecoAsync(ProdutosFiltroPreco produtosFiltroParams)
        {
            var produtos = await GetAsync();
            if (produtosFiltroParams.Preco.HasValue && !string.IsNullOrEmpty(produtosFiltroParams.PrecoCriterio))
            {
                if (produtosFiltroParams.PrecoCriterio.Equals("maior"))
                {
                    produtos = produtos.Where(p => p.Preco >= produtosFiltroParams.Preco.Value);
                }
                else if (produtosFiltroParams.PrecoCriterio.Equals("menor"))
                {
                    produtos = produtos.Where(p => p.Preco <= produtosFiltroParams.Preco.Value);
                }
                else if (produtosFiltroParams.PrecoCriterio.Equals("igual"))
                {
                    produtos = produtos.Where(p => p.Preco == produtosFiltroParams.Preco.Value);
                }
            }

            var produtosFiltrados = await produtos.ToPagedListAsync(produtosFiltroParams.PageNumber, produtosFiltroParams.PageSize);

            return produtosFiltrados;
        }
    }
}
