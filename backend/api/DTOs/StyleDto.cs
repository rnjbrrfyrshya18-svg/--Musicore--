namespace api.DTOs;

public record AddStyleDto
(
    string Name,
    string InstruName
);
public record ShowStyleDto
(
    string Name,
    string[] Branchs
);