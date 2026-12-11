namespace backend.Dtos;

public record WorkshopDto(int Id, string Code, string Name, string Building);

public record UserDto(int Id, string Username, string FullName, string Role);

public record LoginRequestDto(string Username, string Password);

public record LoginResponseDto(string Token, UserDto User);

public record CreateRequestDto(string Title, string Description, int WorkshopId);

public record AssignRequestDto(int? AssigneeUserId);

public record UpdateStatusDto(string NewStatus);

public record InstrumentRequestDto(
    int Id,
    int Number,
    string Title,
    string Description,
    int WorkshopId,
    string WorkshopName,
    string Status,
    int CreatedByUserId,
    string CreatedByFullName,
    int? AssigneeUserId,
    string? AssigneeFullName,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
