using APICatalogo.Context;
using APICatalogo.DTOs;
using APICatalogo.Models;
using APICatalogo.Pagination;
using APICatalogo.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace APICatalogo.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        private readonly IUnitOfWork _uof;
        private readonly IMapper _mapper;

        public ProdutosController(IUnitOfWork uof, IMapper mapper)
        {
            _uof = uof;
            _mapper = mapper;
        }

        [HttpGet("v1/api/produtos")]
        public ActionResult<IEnumerable<ProdutoDTO>> Get()
        {
          var produtos = _uof.ProdutoRepository.GetAsync();

          var produtosDTO = _mapper.Map<IEnumerable<ProdutoDTO>>(produtos);
            return Ok(produtosDTO);
        }

        [HttpGet("v1/api/produtos/pagination")]
        public ActionResult<IEnumerable<ProdutoDTO>> Get([FromQuery] ProdutosParameters produtosParams)
        {
            var produtos = _uof.ProdutoRepository.GetProdutosAsync(produtosParams);
            var produtosDTO = _mapper.Map<IEnumerable<ProdutoDTO>>(produtos);
            return Ok(produtosDTO);
        }

        [HttpGet("v1/api/produtos/filter/preco/pagination")]
        public async Task<ActionResult<IEnumerable<ProdutoDTO>>> GetProdutosFilterPreco([FromQuery] ProdutosFiltroPreco produtosFiltroPrecoParams)
            {
            var produtos = await _uof.ProdutoRepository.GetProdutosFiltroPrecoAsync(produtosFiltroPrecoParams);
            var metadados = new
            {
                produtos.Count,
                produtos.PageSize,
                produtos.PageCount,
                produtos.TotalItemCount,
                produtos.HasNextPage,
                produtos.HasPreviousPage
            };
            Response.Headers.Append("X-Pagination", System.Text.Json.JsonSerializer.Serialize(metadados));
            var produtosDTO = _mapper.Map<IEnumerable<ProdutoDTO>>(produtos);
            return Ok(produtosDTO);
        }

        [HttpGet("v1/api/produtos/{id}")]
        public async Task<ActionResult<ProdutoDTO>> Get(int id)
        {
            var produto =  await _uof.ProdutoRepository.GetAsync(id); 
            if (produto is null)
            {
                return NotFound("Produto não encontrado");
            }

            var produtoDTO = _mapper.Map<ProdutoDTO>(produto);

            return Ok(produtoDTO);
        }

        [HttpPost("v1/api/produtos")]
        public async Task<ActionResult<ProdutoDTO>> Post(ProdutoDTO produtoDTO)
        {
            if (produtoDTO is null)
            {
                return BadRequest();
            }

            var produto = _mapper.Map<Produto>(produtoDTO);
            var novoProduto = _uof.ProdutoRepository.Create(produto);
            await _uof.CommitAsync();
            var novoProdutoDTO = _mapper.Map<ProdutoDTO>(produto);


            return Ok(novoProdutoDTO);
        }

        [HttpPatch("v1/api/produtos/{id}/UpdatePartial")]
        public async Task<ActionResult<ProdutoDTOUpdateResponse>> Patch(int id, JsonPatchDocument<ProdutoDTOUpdateRequest> patchProdutDTO)
        {
            if (patchProdutDTO is null || id<=0)
            {
                return BadRequest();
            }
            var produto = await _uof.ProdutoRepository.GetAsync(id);
            if (produto is null)
            {
                return NotFound("Produto não encontrado");
            }
            var produtoDTOUpdateRequest = _mapper.Map<ProdutoDTOUpdateRequest>(produto);
            patchProdutDTO.ApplyTo(produtoDTOUpdateRequest, ModelState);
            if(!ModelState.IsValid || !TryValidateModel(produtoDTOUpdateRequest))
            { 
                return BadRequest(ModelState);
            }

            _mapper.Map(produtoDTOUpdateRequest, produto);
            _uof.ProdutoRepository.Update(produto);
            await _uof.CommitAsync();
            var produtoDTOUpdateResponse = _mapper.Map<ProdutoDTOUpdateResponse>(produto);
            return Ok(produtoDTOUpdateResponse);
        }

        [HttpPut("v1/api/produtos/{id}")]
        public async Task<ActionResult<ProdutoDTO>> Put(int id, ProdutoDTO produtoDTO)
        {
            if (id != produtoDTO.Id)
            {
                return BadRequest();
            }

            var produto = _mapper.Map<Produto>(produtoDTO);

            var produtoAtualizado = _uof.ProdutoRepository.Update(produto);
            await _uof.CommitAsync();

            var produtoAtualizadoDTO = _mapper.Map<ProdutoDTO>(produto);
            return Ok(produtoAtualizadoDTO);
        }

        [HttpDelete("v1/api/produtos/{id}")]
        public ActionResult<ProdutoDTO> Delete(int id) 
        { 
            var produto = _uof.ProdutoRepository.GetAsync(id);

            if (produto is null)
            {
                return NotFound("Produto não encontrado");
            }

            var produtoDeletado = _uof.ProdutoRepository.Delete(id);
            _uof.CommitAsync();

            var produtoDeletadoDTO = _mapper.Map<ProdutoDTO>(produtoDeletado);
            return Ok(produto);
        }

    }
}
