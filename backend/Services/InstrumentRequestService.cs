using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class InstrumentRequestService : IInstrumentRequestService
{
    private readonly AppDbContext _db;

    public InstrumentRequestService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<InstrumentRequestDto>> GetRequestsAsync(
        int currentUserId,
        string currentUserRole,
        string? statusFilter = null,
        int? workshopFilter = null,
        CancellationToken ct = default)
    {
        var query = _db.InstrumentRequests
            .Include(r => r.Workshop)
            .Include(r => r.CreatedByUser)
            .Include(r => r.AssigneeUser)
            .AsNoTracking()
            .AsQueryable();

        // Ролевая фильтрация: инженеры видят назначенные на них либо нераспределенные заявки New
        if (currentUserRole == UserRole.Engineer.ToString())
        {
            query = query.Where(r => r.AssigneeUserId == currentUserId || (r.AssigneeUserId == null && r.Status == RequestStatus.New));
        }

        if (!string.IsNullOrWhiteSpace(statusFilter))
        {
            query = query.Where(r => r.Status == statusFilter.Trim());
        }

        if (workshopFilter.HasValue && workshopFilter.Value > 0)
        {
            query = query.Where(r => r.WorkshopId == workshopFilter.Value);
        }

        var list = await query
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);

        return list.Select(MapToDto).ToList();
    }

    public async Task<InstrumentRequestDto?> GetRequestByIdAsync(int id, CancellationToken ct = default)
    {
        var req = await _db.InstrumentRequests
            .Include(r => r.Workshop)
            .Include(r => r.CreatedByUser)
            .Include(r => r.AssigneeUser)
            .AsNoTracking()
            .SingleOrDefaultAsync(r => r.Id == id, ct);

        return req == null ? null : MapToDto(req);
    }

    public async Task<InstrumentRequestDto> CreateRequestAsync(CreateRequestDto dto, int currentUserId, CancellationToken ct = default)
    {
        var title = dto.Title?.Trim() ?? string.Empty;
        var description = dto.Description?.Trim() ?? string.Empty;

        if (title.Length < 5 || title.Length > 120)
            throw new ArgumentException("Наименование прибора должно содержать от 5 до 120 символов.");

        if (description.Length < 10)
            throw new ArgumentException("Описание должно содержать не менее 10 символов.");

        var workshopExists = await _db.Workshops.AnyAsync(w => w.Id == dto.WorkshopId, ct);
        if (!workshopExists)
            throw new ArgumentException("Указанный производственный цех не найден в справочнике.");

        // Получение следующего номера заявки
        var lastNumber = await _db.InstrumentRequests.MaxAsync(r => (int?)r.Number, ct) ?? 100;
        var nextNumber = lastNumber + 1;

        var request = new InstrumentRequest
        {
            Number = nextNumber,
            Title = title,
            Description = description,
            WorkshopId = dto.WorkshopId,
            Status = RequestStatus.New,
            CreatedByUserId = currentUserId,
            AssigneeUserId = null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.InstrumentRequests.Add(request);
        await _db.SaveChangesAsync(ct);

        return (await GetRequestByIdAsync(request.Id, ct))!;
    }

    public async Task<InstrumentRequestDto> AssignRequestAsync(
        int id,
        AssignRequestDto dto,
        int currentUserId,
        string currentUserRole,
        CancellationToken ct = default)
    {
        if (currentUserRole != UserRole.Dispatcher.ToString() && currentUserRole != UserRole.Admin.ToString())
            throw new UnauthorizedAccessException("Назначение исполнителя доступно только диспетчеру или администратору.");

        var req = await _db.InstrumentRequests.SingleOrDefaultAsync(r => r.Id == id, ct);
        if (req == null)
            throw new KeyNotFoundException($"Заявка с ID {id} не найдена.");

        if (req.Status != RequestStatus.New)
            throw new InvalidOperationException($"Назначение исполнителя возможно только для заявок в статусе 'New'. Текущий статус: '{req.Status}'.");

        if (dto.AssigneeUserId.HasValue)
        {
            var engineer = await _db.Users
                .AsNoTracking()
                .SingleOrDefaultAsync(u => u.Id == dto.AssigneeUserId.Value, ct);

            if (engineer == null)
                throw new ArgumentException("Указанный сотрудник не найден.");

            if (engineer.Role != UserRole.Engineer && engineer.Role != UserRole.Admin)
                throw new ArgumentException("Исполнителем может быть назначен только инженер-метролог.");

            req.AssigneeUserId = dto.AssigneeUserId.Value;
        }
        else
        {
            req.AssigneeUserId = null;
        }

        req.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return (await GetRequestByIdAsync(req.Id, ct))!;
    }

    public async Task<InstrumentRequestDto> UpdateStatusAsync(
        int id,
        UpdateStatusDto dto,
        int currentUserId,
        string currentUserRole,
        CancellationToken ct = default)
    {
        var req = await _db.InstrumentRequests.SingleOrDefaultAsync(r => r.Id == id, ct);
        if (req == null)
            throw new KeyNotFoundException($"Заявка с ID {id} не найдена.");

        var targetStatus = dto.NewStatus?.Trim();
        if (string.IsNullOrWhiteSpace(targetStatus) || !RequestStatus.All.Contains(targetStatus))
            throw new ArgumentException($"Недопустимый статус: '{targetStatus}'.");

        if (req.Status == RequestStatus.Closed || req.Status == RequestStatus.Cancelled)
            throw new InvalidOperationException($"Заявка находится в терминальном статусе '{req.Status}' и не может быть изменена.");

        if (targetStatus == RequestStatus.InProgress)
        {
            if (req.Status != RequestStatus.New)
                throw new InvalidOperationException("Перевод в статус 'InProgress' возможен только из статуса 'New'.");

            if (req.AssigneeUserId == null)
                throw new InvalidOperationException("Нельзя взять в работу заявку без назначенного исполнителя.");

            if (currentUserRole == UserRole.Engineer.ToString() && req.AssigneeUserId != currentUserId)
                throw new UnauthorizedAccessException("Инженер-метролог может переводить в работу только свои назначенные заявки.");
        }
        else if (targetStatus == RequestStatus.Closed)
        {
            if (req.Status != RequestStatus.InProgress)
                throw new InvalidOperationException("Завершить заявку ('Closed') можно только после перевода в статус 'InProgress'.");

            if (currentUserRole == UserRole.Engineer.ToString() && req.AssigneeUserId != currentUserId)
                throw new UnauthorizedAccessException("Инженер-метролог может закрывать только свои заявки.");
        }
        else if (targetStatus == RequestStatus.Cancelled)
        {
            if (currentUserRole != UserRole.Dispatcher.ToString() && currentUserRole != UserRole.Admin.ToString())
                throw new UnauthorizedAccessException("Отмена заявки доступна только диспетчеру или администратору.");
        }
        else if (targetStatus == RequestStatus.New)
        {
            if (currentUserRole != UserRole.Admin.ToString())
                throw new UnauthorizedAccessException("Сброс заявки в статус 'New' доступен только администратору.");
        }

        req.Status = targetStatus;
        req.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return (await GetRequestByIdAsync(req.Id, ct))!;
    }

    private static InstrumentRequestDto MapToDto(InstrumentRequest r)
    {
        return new InstrumentRequestDto(
            r.Id,
            r.Number,
            r.Title,
            r.Description,
            r.WorkshopId,
            r.Workshop?.Name ?? "Неизвестный цех",
            r.Status,
            r.CreatedByUserId,
            r.CreatedByUser?.FullName ?? "Неизвестный автор",
            r.AssigneeUserId,
            r.AssigneeUser?.FullName,
            r.CreatedAt,
            r.UpdatedAt
        );
    }
}
