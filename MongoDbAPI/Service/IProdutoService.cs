using MongoDbAPI.Domain.Contracts;

namespace MongoDbAPI.Service
{
    public interface IProdutoService
    {
        Task<ProdutoDto?> GetProductByIdAsync(string id);
        Task<IEnumerable<ProdutoDto>> GetAllProductsAsync();
        Task<ProdutoDto> CreateProductAsync(CreateProdutodto createProductDto);

        Task<ProdutoDto> UpdateProductAsync(string id, UpdateProdutoDto updateProductDto);

        Task<bool> DeleteProductAsync(string id);
    }
}
