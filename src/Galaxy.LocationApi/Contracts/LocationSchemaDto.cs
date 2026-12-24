namespace Galaxy.LocationApi.Contracts;

public sealed record LocationSchemaDto(
    IReadOnlyList<LocationDto> Locations,
    IReadOnlyList<CinemaDto> Cinemas,
    IReadOnlyList<ScreenDto> Screens,
    IReadOnlyList<SeatMatrixTemplateDto> SeatMatrixTemplates);
