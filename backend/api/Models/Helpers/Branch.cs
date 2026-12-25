using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace api.Models.Helpers;

public record Branch
(
    [property: BsonId, BsonRepresentation(BsonType.ObjectId)] string? Id,
    string Name,
    string InstruName,
    string StyleName
);