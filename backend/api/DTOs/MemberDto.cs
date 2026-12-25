using api.Enums;

namespace api.DTOs;

public record MemberDto
(
    string Name,
    string Country,
    Gender Gender
// int Age
);