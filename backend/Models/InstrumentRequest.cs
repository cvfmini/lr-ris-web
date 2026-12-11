namespace backend.Models;

public static class RequestStatus
{
    public const string New = "New";
    public const string InProgress = "InProgress";
    public const string Closed = "Closed";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All = [New, InProgress, Closed, Cancelled];
}

public class InstrumentRequest
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int WorkshopId { get; set; }
    public Workshop? Workshop { get; set; }
    public string Status { get; set; } = RequestStatus.New;

    public int CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public int? AssigneeUserId { get; set; }
    public User? AssigneeUser { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
