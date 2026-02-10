using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MongoDbAPI.Domain.Contracts
{
    public record CreateProdutodto
    {
        [Required(ErrorMessage = "Informe um nome valido")]
        [JsonPropertyName("nome")]
        public string Nome { get; init; } = string.Empty;

        [Required(ErrorMessage = "Informe uma descrição valida")]
        [JsonPropertyName("descricao")]
        public string Descricao { get; init; } = string.Empty;

        [Required(ErrorMessage = "Informe um preço valido")]
        [JsonPropertyName("preco")]
        public decimal Preco { get; init; }

    }
    public record UpdateProdutoDto
    {
        [Required(ErrorMessage = "Informe um nome valido")]
        [JsonPropertyName("nome")]
        public string Nome { get; init; } = string.Empty;
        [Required(ErrorMessage = "Informe uma descrição valida")]
        [JsonPropertyName("descricao")]
        public string Descricao { get; init; } = string.Empty;
        [Required(ErrorMessage = "Informe um preço valido")]
        [JsonPropertyName("preco")]
        public decimal Preco { get; init; }
    }

    public record ProdutoDto
    {
        [JsonPropertyName("id")]
        public string Id { get; init; } = string.Empty;
        [JsonPropertyName("nome")]
        public string Nome { get; init; } = string.Empty;
        [JsonPropertyName("descricao")]
        public string Descricao { get; init; } = string.Empty;
        [JsonPropertyName("preco")]
        public decimal Preco { get; init; }
    }

    public record DeleteProduto 
    {
        [JsonPropertyName("id")]
        public string Id { get; init; } = string.Empty;
    }
}
