using Application.Dto.Service;

namespace Application.Dto.Workshop;

public record WorkshopServicesDto(
    string WorkshopName,
    string PhoneNumber,
    IEnumerable<ServiceBaseResponseDto> WorkshopServices);