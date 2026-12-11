namespace backend.Models;

public enum UserRole
{
    Dispatcher,
    Engineer,
    Supervisor,
    Admin
}

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }

    public ICollection<InstrumentRequest> CreatedRequests { get; set; } = new List<InstrumentRequest>();
    public ICollection<InstrumentRequest> AssignedRequests { get; set; } = new List<InstrumentRequest>();
}
