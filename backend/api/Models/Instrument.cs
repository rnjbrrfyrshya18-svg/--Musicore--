using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace api.Models;

public record Instrument
(
     [property: BsonId, BsonRepresentation(BsonType.ObjectId)] string? Id,
     string Name,
     string[] Styles
);