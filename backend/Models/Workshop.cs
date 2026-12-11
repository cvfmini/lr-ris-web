namespace backend.Models;

public class Workshop
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Building { get; set; } = string.Empty;

    public ICollection<InstrumentRequest> Requests { get; set; } = new List<InstrumentRequest>();
}
