using MongoDB.Driver;
using MongoDbAPI.Data;
using MongoDbAPI.Domain.Contracts;
using MongoDbAPI.Domain.Model;
using MongoDbAPI.Service;

namespace MongoDbAPI.Service
{
    public class ProdutoService : IProdutoService
    {
        private readonly AppDbContext _context;

        public ProdutoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProdutoDto> CreateProductAsync(CreateProdutodto createProdutoDto)
        {
            ValidarCreateDto(createProdutoDto);

            var produto = new Produto
            {
                Nome = createProdutoDto.Nome,
                Descricao = createProdutoDto.Descricao,
                Preco = createProdutoDto.Preco,
            };

            try
            {
                // Note que o AppDbContext também deve ter a propriedade renomeada para ColecaoProdutos ou similar
                await _context.ProdutoColletion.InsertOneAsync(produto);
                return MapearParaDto(produto);
            }
            catch (Exception ex)
            {
                throw new MongoException($"Falha ao criar produto: {ex.Message}");
            }
        }

        public async Task<IEnumerable<ProdutoDto>> GetAllProductsAsync()
        {
            try
            {
                var produtos = await _context.ProdutoColletion.Find(Builders<Produto>.Filter.Empty)
                    .ToListAsync();
                return produtos.Select(MapearParaDto);
            }
            catch (Exception ex)
            {
                throw new MongoException($"Falha ao recuperar produtos: {ex.Message}");
            }
        }

        public async Task<ProdutoDto?> GetProductByIdAsync(string id)
        {
            ValidarObjectId(id);

            try
            {
                var filtro = Builders<Produto>.Filter.Eq(p => p.Id, id);
                var produto = await _context.ProdutoColletion.Find(filtro).FirstOrDefaultAsync()
                    ?? throw new MongoException($"Produto com ID {id} não encontrado");

                return MapearParaDto(produto);
            }
            catch (Exception ex) when (ex is not MongoException)
            {
                throw new MongoException($"Erro no banco de dados: {ex.Message}");
            }
        }

        public async Task<ProdutoDto> UpdateProductAsync(string id, UpdateProdutoDto updateProdutoDto)
        {
            ValidarObjectId(id);
            ValidarUpdateDto(updateProdutoDto);

            try
            {
                var update = Builders<Produto>.Update
                    .Set(p => p.Nome, updateProdutoDto.Nome)
                    .Set(p => p.Descricao, updateProdutoDto.Descricao)
                    .Set(p => p.Preco, updateProdutoDto.Preco);

                var produto = await _context.ProdutoColletion.FindOneAndUpdateAsync(
                    Builders<Produto>.Filter.Eq(p => p.Id, id),
                    update,
                    new FindOneAndUpdateOptions<Produto> { ReturnDocument = ReturnDocument.After }
                ) ?? throw new MongoException($"Produto com ID {id} não encontrado");

                return MapearParaDto(produto);
            }
            catch (Exception ex) when (ex is not MongoException)
            {
                throw new MongoException($"Falha ao atualizar produto: {ex.Message}");
            }
        }

        public async Task<bool> DeleteProductAsync(string id)
        {
            ValidarObjectId(id);

            try
            {
                var resultado = await _context.ProdutoColletion.DeleteOneAsync(p => p.Id == id);
                if (resultado.DeletedCount == 0)
                    throw new MongoException($"Produto com ID {id} não encontrado");

                return true;
            }
            catch (Exception ex) when (ex is not MongoException)
            {
                throw new MongoException($"Falha ao deletar produto: {ex.Message}");
            }
        }

        

        private static void ValidarObjectId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new MongoException("O ID do produto não pode ser vazio");

            if (!MongoDB.Bson.ObjectId.TryParse(id, out _))
                throw new MongoException("Formato de ObjectId do MongoDB inválido");
        }

        private static void ValidarCreateDto(CreateProdutodto dto)
        {
            if (dto == null)
                throw new MongoException("Dados do produto são obrigatórios");

            if (string.IsNullOrEmpty(dto.Nome))
                throw new MongoException("O nome do produto é obrigatório");
        }

        private static void ValidarUpdateDto(UpdateProdutoDto dto)
        {
            if (dto == null)
                throw new MongoException("Dados para atualização são obrigatórios");

            if (string.IsNullOrEmpty(dto.Nome))
                throw new MongoException("O nome do produto é obrigatório");
        }

        private static ProdutoDto MapearParaDto(Produto produto) => new()
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco
        };
    }
}