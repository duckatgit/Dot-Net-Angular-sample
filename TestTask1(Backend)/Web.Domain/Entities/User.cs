using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Web.Domain.Entities
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("Username")]
        public string? Name { get; set; }

        [BsonElement("Email")]
        public string? Email { get; set; }

        [BsonElement("PhoneNumber")]
        public string? PhoneNumber { get; set; }

        [BsonElement("Address")]
        public string? Address { get; set; }

        [BsonElement("CreatedDate")]
        public DateTime CreatedDate { get; set; }

        [BsonElement("LastModifiedDate")]
        public DateTime? LastModifiedDate { get; set; }
        
        [BsonElement("IsDeleted")]
        public bool IsDeleted { get; set; }

    }
}
