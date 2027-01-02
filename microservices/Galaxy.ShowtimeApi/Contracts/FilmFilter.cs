namespace Galaxy.ShowtimeApi.Contracts;

/// <summary>List filter for <c>GET /v1/films</c>: <c>?isActive=true</c>.</summary>
public sealed record FilmFilter(bool? IsActive = null);
