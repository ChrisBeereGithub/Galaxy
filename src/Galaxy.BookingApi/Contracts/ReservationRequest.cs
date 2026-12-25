using System.ComponentModel.DataAnnotations;

namespace Galaxy.BookingApi.Contracts;

public sealed class ReservationRequest : IValidatableObject
{
    public Guid CustomerId { get; set; }
    public Guid ShowtimeId { get; set; }
    public List<ReservationSeatRequest?>? Seats { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CustomerId == Guid.Empty)
            yield return new ValidationResult("CustomerId must not be empty.", [nameof(CustomerId)]);
        if (ShowtimeId == Guid.Empty)
            yield return new ValidationResult("ShowtimeId must not be empty.", [nameof(ShowtimeId)]);
        if (Seats is null || Seats.Count is < 1 or > 100)
        {
            yield return new ValidationResult("Provide between 1 and 100 seats.", [nameof(Seats)]);
            yield break;
        }

        var seatIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        decimal total = 0;
        for (var i = 0; i < Seats.Count; i++)
        {
            var seat = Seats[i];
            if (seat is null)
            {
                yield return new ValidationResult("Seat cannot be null.", [$"Seats[{i}]"]);
                continue;
            }

            if (!ValidText(seat.SeatId, 10))
                yield return new ValidationResult("SeatId must be 1 to 10 printable ASCII characters without leading or trailing whitespace.", [$"Seats[{i}].SeatId"]);
            else if (!seatIds.Add(seat.SeatId!))
                yield return new ValidationResult("Seat IDs must be unique.", [$"Seats[{i}].SeatId"]);

            if (!ValidText(seat.TicketCategory, 20))
                yield return new ValidationResult("TicketCategory must be 1 to 20 printable ASCII characters without leading or trailing whitespace.", [$"Seats[{i}].TicketCategory"]);
            if (seat.Price is not decimal price || price is < 0 or > 9999.99m || decimal.Round(price, 2) != price)
                yield return new ValidationResult("Price must be between 0 and 9999.99 with at most two decimal places.", [$"Seats[{i}].Price"]);
            else
                total += price;
        }

        if (total > 999999.99m)
            yield return new ValidationResult("The total cannot exceed 999999.99.", [nameof(Seats)]);
    }

    private static bool ValidText(string? value, int maxLength) =>
        !string.IsNullOrWhiteSpace(value) && value.Length <= maxLength && value == value.Trim() &&
        value.All(c => c is >= ' ' and <= '~');
}

public sealed class ReservationSeatRequest
{
    public string? SeatId { get; set; }
    public string? TicketCategory { get; set; }
    public decimal? Price { get; set; }
}

public sealed record ReservationResponse(
    Guid BookingId, string BookingReference, Guid CustomerId, Guid ShowtimeId, string Status,
    decimal TotalAmount, DateTime ExpiresAt, DateTime CreatedAt, IReadOnlyList<ReservationSeatResponse> Seats);

public sealed record ReservationSeatResponse(string SeatId, string TicketCategory, decimal Price, string Status);
