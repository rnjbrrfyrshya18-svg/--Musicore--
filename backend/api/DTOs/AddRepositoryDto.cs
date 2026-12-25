namespace api.DTOs;

public record AddRepositoryDto
(
    string Name,
    string Instrument,
    string Style,
    string Branch,
    string Bio 
);