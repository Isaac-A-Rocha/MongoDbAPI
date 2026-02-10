using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoDbAPI.Domain.Contracts;
using MongoDbAPI.Domain.Model;

namespace MongoDbAPI.Data
{
    public class AppDbContext
    {
        public IMongoCollection<Produto> ProdutoColletion { get; }

        public AppDbContext(IOptions<MongoDBSettings> settings) // injeção de dependência para obter as configurações do MongoDB
        {
          MongoClient client = new MongoClient(settings.Value.ConnectionURI); // cria uma instância do cliente MongoDB usando a URI de conexão fornecida

            IMongoDatabase database = client.GetDatabase(settings.Value.DatabaseName); // obtém uma referência ao banco de dados especificado nas configurações

            ProdutoColletion = database.GetCollection<Produto>(settings.Value.CollectionName); // obtém uma referência à coleção de produtos especificada nas configurações
        }
    }
}
