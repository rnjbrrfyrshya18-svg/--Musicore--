namespace api.DTOs;

public record AddInstruDto
(
  string Name
);
public record ShowInstruDto
(
    string Name,
    ShowStyleDto[] Styles
);