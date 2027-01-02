namespace Galaxy.LocationApi.Contracts;

public sealed record SeatMatrixTemplateDto(Guid TemplateId, string Name, string TemplateJson, DateTime UpdatedAt);
