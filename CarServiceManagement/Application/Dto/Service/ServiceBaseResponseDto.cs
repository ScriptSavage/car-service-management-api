namespace Application.Dto.Service;

public record ServiceBaseResponseDto(
    string Name,
    string Description,
    decimal Price,
    int? DurationInMinutes);