using CP_Microservices.Models;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using StackExchange.Redis;
using System.Text.Json;

namespace CP_Microservices.Services
{
    public class UsuarioService
    {
        private readonly IMongoCollection<Usuario> _usuarios;
        private readonly IDatabase _redisDb;
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(15);

        public UsuarioService(IConfiguration config)
        {
            var mongoClient = new MongoClient(config["MongoDb:ConnectionString"]);
            var database = mongoClient.GetDatabase(config["MongoDb:DatabaseName"]);
            _usuarios = database.GetCollection<Usuario>("usuarios");

            var redis = ConnectionMultiplexer.Connect(config["Redis:ConnectionString"]);
            _redisDb = redis.GetDatabase();
        }

        public async Task<Usuario?> ObterUsuarioAsync(string userId)
        {
            string cacheKey = $"usuario:{userId}";
            try
            {
                var usuarioJson = await _redisDb.StringGetAsync(cacheKey);
                if (!usuarioJson.IsNullOrEmpty)
                {
                    return JsonSerializer.Deserialize<Usuario>(usuarioJson!);
                }

                var usuario = await _usuarios.Find(u => u.Id == userId).FirstOrDefaultAsync();
                if (usuario != null)
                {
                    await _redisDb.StringSetAsync(cacheKey, JsonSerializer.Serialize(usuario), _cacheExpiration);
                }
                return usuario;
            }
            catch (Exception ex)
            {
                // Logar o erro (ex: ILogger) - aqui apenas relançando
                throw new ApplicationException("Erro ao obter usuário", ex);
            }
        }
    }
}
