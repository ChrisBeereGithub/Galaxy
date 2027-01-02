namespace Galaxy.BookingApi.Constants;

public static class BookingStatus
{
    public const string Reserved = "RESERVED";
    public const string Confirmed = "CONFIRMED";
    public const string Expired = "EXPIRED";
}

public static class SeatStatus
{
    public const string Reserved = "RESERVED";
    public const string Confirmed = "CONFIRMED";
}

public static class PaymentStatus
{
    public const string Authorized = "AUTHORIZED";
    public const string AuthDeclined = "AUTH_DECLINED";
    public const string CapturePending = "CAPTURE_PENDING";
    public const string ReadyForCapture = "READY_FOR_CAPTURE";
    public const string Captured = "CAPTURED";
    public const string CaptureReview = "CAPTURE_REVIEW";
    public const string Voided = "VOIDED";
}

public static class CheckoutOutboxStatus
{
    public const string Pending = "PENDING";
    public const string Cancelled = "CANCELLED";
    public const string Published = "PUBLISHED";
}
