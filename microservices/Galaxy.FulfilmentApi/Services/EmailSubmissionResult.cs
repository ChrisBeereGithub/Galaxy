namespace Galaxy.FulfilmentApi.Services;

public enum EmailSubmissionResult
{
    Sent,
    CustomerNotFound,
    SmtpFailure,
    TimedOut
}
