using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace Galaxy.ServiceDefaults.Writes;

/// <summary>Rejects strings that are not valid JSON, so the SQL Server <c>json</c> columns never see malformed input.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class ValidJsonAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string text)
        {
            return ValidationResult.Success;
        }

        try
        {
            using var _ = JsonDocument.Parse(text);
            return ValidationResult.Success;
        }
        catch (JsonException)
        {
            return new ValidationResult(
                $"The field {validationContext.DisplayName} must contain valid JSON.",
                validationContext.MemberName is null ? null : [validationContext.MemberName]);
        }
    }
}
