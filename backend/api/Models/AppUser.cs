using api.DTOs;
using api.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace api.Models;

public record AppUser
(
    [property: BsonId, BsonRepresentation(BsonType.ObjectId)] string? Id,
    string UserName,
    string Email,
    string Password,
    string ConfirmPassword,
    Gender Gender,
    DateOnly DateOfBirth,
    string Bio,
    int FollowersCounts,
    int FollowingCounts,
    string Country,
    int RepositoryCount,
    ShowInstruDto[] Instruments
);