using Microsoft.AspNetCore.Mvc;
using MongoDbAPI.Domain.Contracts;
using MongoDbAPI.Service;
using MongoDB.Driver;

namespace MongoDbAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // O endpoint será api/produto
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoService _produtoService;
        private readonly ILogger<ProdutoController> _logger;

        public ProdutoController(IProdutoService produtoService, ILogger<ProdutoController> logger)
        {
            _produtoService = produtoService;
            _logger = logger;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProdutoDto>> CriarProduto([FromBody] CreateProdutodto dto)
        {
            try
            {
                var produto = await _produtoService.CreateProductAsync(dto);
                // Retorna 201 Created e o link para buscar esse produto específico
                return CreatedAtAction(nameof(GetProdutoPorId), new { id = produto.Id }, produto);
            }
            catch (MongoException ex)
            {
                _logger.LogError(ex, "Erro ao criar produto");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProdutoDto>> GetProdutoPorId([FromRoute] string id)
        {
            try
            {
                var produto = await _produtoService.GetProductByIdAsync(id);
                return Ok(produto);
            }
            catch (MongoException ex)
            {
                _logger.LogError(ex, "Erro ao recuperar produto {ProdutoId}", id);
                // Se a mensagem contém "não encontrado", retorna 404, senão 400
                return ex.Message.Contains("não encontrado") ? NotFound(ex.Message) : BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ProdutoDto>>> ListarTodosProdutos()
        {
            try
            {
                var produtos = await _produtoService.GetAllProductsAsync();
                return Ok(produtos);
            }
            catch (MongoException ex)
            {
                _logger.LogError(ex, "Erro ao recuperar todos os produtos");
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProdutoDto>> AtualizarProduto([FromRoute] string id, [FromBody] UpdateProdutoDto dto)
        {
            try
            {
                var produto = await _produtoService.UpdateProductAsync(id, dto);
                return Ok(produto);
            }
            catch (MongoException ex)
            {
                _logger.LogError(ex, "Erro ao atualizar produto {ProdutoId}", id);
                return ex.Message.Contains("não encontrado") ? NotFound(ex.Message) : BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletarProduto([FromRoute] string id)
        {
            try
            {
                await _produtoService.DeleteProductAsync(id);
                return NoContent(); // 204 indica que a operação foi um sucesso mas não há conteúdo para retornar
            }
            catch (MongoException ex)
            {
                _logger.LogError(ex, "Erro ao deletar produto {ProdutoId}", id);
                return ex.Message.Contains("não encontrado") ? NotFound(ex.Message) : BadRequest(ex.Message);
            }
        }
    }
}