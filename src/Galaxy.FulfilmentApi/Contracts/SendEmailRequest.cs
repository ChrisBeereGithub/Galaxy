using System.ComponentModel.DataAnnotations;

namespace Galaxy.FulfilmentApi.Contracts;

public sealed record SendEmailRequest(
    [Range(1, int.MaxValue)] int CustomerId,
    [Required, StringLength(255), RegularExpression(@"^[^\r\n]*$")] string Subject,
    [Required(AllowEmptyStrings = true), StringLength(32768)] string Body);
