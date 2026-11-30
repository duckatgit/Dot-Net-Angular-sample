using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Web.Domain.Entities
{
    public class Product
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("ProductName")]
        public string? ProductName { get; set; }

        [BsonElement("Description")]
        public string? Description { get; set; }

        [BsonElement("Price")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal? Price { get; set; }

        [BsonElement("CreatedDate")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime CreatedDate { get; set; }

        [BsonElement("LastModifiedDate")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? LastModifiedDate { get; set; }

        [BsonElement("IsDeleted")]
        public bool IsDeleted { get; set; }

    }
}
