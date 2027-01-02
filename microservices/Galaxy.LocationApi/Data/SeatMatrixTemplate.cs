namespace Galaxy.LocationApi.Data;

public sealed class SeatMatrixTemplate
{
    public Guid TemplateId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string TemplateJson { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}
