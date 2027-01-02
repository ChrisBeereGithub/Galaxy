using System.ComponentModel.DataAnnotations;

namespace Galaxy.FulfilmentApi.Contracts;

public sealed record SendEmailRequest(
    Guid CustomerId,
    [Required, StringLength(255), RegularExpression(@"^[^\r\n]*$")] string Subject,
    [Required(AllowEmptyStrings = true), StringLength(32768)] string Body) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CustomerId == Guid.Empty)
            yield return new ValidationResult("CustomerId must not be empty.", [nameof(CustomerId)]);
    }
}
