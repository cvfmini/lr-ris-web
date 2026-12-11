using backend.Dtos;

namespace backend.Services;

public interface IInstrumentRequestService
{
    Task<List<InstrumentRequestDto>> GetRequestsAsync(int currentUserId, string currentUserRole, string? statusFilter = null, int? workshopFilter = null, CancellationToken ct = default);
    Task<InstrumentRequestDto?> GetRequestByIdAsync(int id, CancellationToken ct = default);
    Task<InstrumentRequestDto> CreateRequestAsync(CreateRequestDto dto, int currentUserId, CancellationToken ct = default);
    Task<InstrumentRequestDto> AssignRequestAsync(int id, AssignRequestDto dto, int currentUserId, string currentUserRole, CancellationToken ct = default);
    Task<InstrumentRequestDto> UpdateStatusAsync(int id, UpdateStatusDto dto, int currentUserId, string currentUserRole, CancellationToken ct = default);
}
