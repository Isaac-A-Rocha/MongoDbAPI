using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MongoDbAPI.Domain.Model
{
    public class Produto
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; } 

        [BsonElement("nome")]
        public string Nome { get; set; } = string.Empty;

        [BsonElement("descricao")] 
        public string Descricao { get; set; } = string.Empty;

        [BsonElement("preco")]
        public decimal Preco { get; set; }
    }
}