using api.Enums;

namespace api.DTOs;

public record RegisterDto
(
    string UserName,
    string Email,
    string Password,
    string ConfirmPassword,
    string Country,
    DateOnly DateOfBirth,
    Gender Gender
);