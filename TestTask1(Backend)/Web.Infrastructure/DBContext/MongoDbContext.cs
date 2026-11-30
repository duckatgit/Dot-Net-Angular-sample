using MongoDB.Driver;
using Web.Domain.Entities;
using Web.Infrastructure.Common.Models;

namespace Web.Infrastructure.DBContext
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(MongoDbSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            _database = client.GetDatabase(settings.DatabaseName);
            CreateIndexesAsync().Wait();
        }

        public IMongoDatabase Database => _database;
        public IMongoCollection<User> Users => _database.GetCollection<User>("Users");
        public IMongoCollection<Product> Products => _database.GetCollection<Product>("Products");

        // Method to create indexes
        private async Task CreateIndexesAsync()
        {
            // Compound index on ProductName for non-deleted products
            var productNameIndexOptions = new CreateIndexOptions<Product>
            {
                Unique = true,
                PartialFilterExpression = Builders<Product>.Filter.Eq(p => p.IsDeleted, false)
            };

            await Products.Indexes.CreateOneAsync(
                new IndexKeysDefinitionBuilder<Product>()
                    .Ascending(p => p.ProductName),
                productNameIndexOptions
            );

            // Compound index on Id and IsDeleted for Products
            await Products.Indexes.CreateOneAsync(
                new IndexKeysDefinitionBuilder<Product>()
                    .Ascending(p => p.Id)
                    .Ascending(p => p.IsDeleted)
            );

            // Compound index on Name and Email for non-deleted users
            var userIndexOptions = new CreateIndexOptions<User>
            {
                Unique = true,
                PartialFilterExpression = Builders<User>.Filter.Eq(u => u.IsDeleted, false)
            };

            await Users.Indexes.CreateOneAsync(
                new IndexKeysDefinitionBuilder<User>()
                    .Ascending(u => u.Name)
                    .Ascending(u => u.Email),
                userIndexOptions
            );

            // Compound index on Id and IsDeleted for Users
            await Users.Indexes.CreateOneAsync(
                new IndexKeysDefinitionBuilder<User>()
                    .Ascending(u => u.Id)
                    .Ascending(u => u.IsDeleted)
            );

            // Index on IsDeleted for Users
            await Users.Indexes.CreateOneAsync(
                new IndexKeysDefinitionBuilder<User>()
                    .Ascending(u => u.IsDeleted)
            );
        }
    }

}
