using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CP_Microservices.Models
{
    public class Usuario
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public DateTime UltimoAcesso { get; set; }
    }
}
