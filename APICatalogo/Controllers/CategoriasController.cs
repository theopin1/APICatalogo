using APICatalogo.Context;
using APICatalogo.DTOs;
using APICatalogo.Models;
using APICatalogo.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APICatalogo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly IUnitOfWork _uof;
        private readonly IMapper _mapper;

        public CategoriasController(IUnitOfWork uof, IMapper mapper)
        {
            _uof = uof;
            _mapper = mapper;
        }


        [HttpGet("v1/api/categorias")]
        public async Task<ActionResult<IEnumerable<CategoriaDTO>>> Get()
        {
            var categorias = await _uof.CategoriaRepository.GetAsync();

            var categoriasDTO = _mapper.Map<IEnumerable<CategoriaDTO>>(categorias);

            return Ok(categoriasDTO);
        }

        [HttpGet("v1/api/categorias/produtos")]
        public async Task<ActionResult<IEnumerable<CategoriaDTO>>> GetCategoriasProdutos()
        {
            
            var categorias = await _uof.CategoriaRepository.GetCategoriaProdutoAsync();

            var categoriasDTO = _mapper.Map<IEnumerable<CategoriaDTO>>(categorias);


            if (categorias is null)
                {
                    return NotFound("Categorias não encontradas");
            }
            return Ok(categoriasDTO);
            
       
        }

        [HttpGet("v1/api/categorias/{id:min(1)}")]
        public async Task<ActionResult<CategoriaDTO>> GetAsync(int id)
        {
            var categoria = await _uof.CategoriaRepository.GetAsync(id);
            if (categoria is null)
            {
                return NotFound("Categoria não encontrada");
            }

            var categoriaDTO = _mapper.Map<CategoriaDTO>(categoria);
            return Ok(categoriaDTO);
        }
        [HttpPost("v1/api/categorias")]

        public async Task<ActionResult<CategoriaDTO>> Post(CategoriaDTO categoriaDTO)
        {
            if (categoriaDTO is null)
            {
                return BadRequest();
            }
            
            var categoria = _mapper.Map<Categoria>(categoriaDTO);
            var novaCategoria = _uof.CategoriaRepository.Create(categoria);
            await _uof.CommitAsync();
            var novaCategoriaDTO = _mapper.Map<CategoriaDTO>(novaCategoria);
            return Ok(novaCategoriaDTO);

        }

        [HttpPut("v1/api/categorias/{id}")]
        public async Task<ActionResult<CategoriaDTO>> Put(int id, CategoriaDTO categoriaDTO)
        {
            if (id != categoriaDTO.Id)
            {
                return BadRequest();
            }
            
            var categoria = _mapper.Map<Categoria>(categoriaDTO);
            var categoriaAtualizada = _uof.CategoriaRepository.Update(categoria);
            await _uof.CommitAsync();
            var categoriaDTOAtualizada = _mapper.Map<CategoriaDTO>(categoriaAtualizada);
            return Ok(categoriaDTOAtualizada);
        }

        [Authorize(policy:"AdminOnly")]
        [HttpDelete("v1/api/categorias/{id}")]
        public async Task<ActionResult<CategoriaDTO>> Delete(int id)
        {
            var categoria = await _uof.CategoriaRepository.GetAsync(id);

            if (categoria is null)
            {
                return NotFound("Categoria não encontrada");
            }

            var categoriaDeletada = _uof.CategoriaRepository.Delete(id);
            await _uof.CommitAsync();
            var categoriaDTODeletada = _mapper.Map<CategoriaDTO>(categoriaDeletada);
            return Ok(categoriaDTODeletada);
        }
    }
}
