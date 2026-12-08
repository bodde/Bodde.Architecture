using Bodde.Common.Extensions;

namespace Bodde.Architecture.Domain.Models;

public class ValidationResult
{
    public bool IsValid => Errors.Count == 0;

    public List<ValidationError> Errors { get; set; } = new List<ValidationError>();
}

public class ValidationError(string errorCode, string errorMessage, string[]? propertyNames = null)
{
    public string[] PropertyNames { get; set; } = propertyNames ?? [];
    public string ErrorCode { get; set; } = errorCode;
    public string ErrorMessage { get; set; } = errorMessage;
    override public string ToString() => ErrorMessage;
}

public class ValidationErrorRequiredField(string propertyName)
    : ValidationError(ErrorCodes.Required, "The field is required.", [propertyName]) {}

public class ValidationErrorInvalidField(string propertyName, string errorMessage)
    : ValidationError(ErrorCodes.InvalidValue, errorMessage, [propertyName]) {}

public class ValidationErrorRelatedResourceNotFound(string propertyName, string resourceName, object? keyValue)
    : ValidationError(
        ErrorCodes.RelatedResourceNotFound,
        $"{resourceName} with key '{keyValue}' was not found.",
        [propertyName]
    ) {}

public class ValidationErrorRelatedResourcesExist(string resourceName, long[] keyValues)
    : ValidationErrorRelatedResourcesExist<long>(resourceName, keyValues) {}

public class ValidationErrorRelatedResourcesExist<TKey>(string resourceName, TKey[] keyValues)
    : ValidationError(
        ErrorCodes.RelatedResourcesExist,
        $"{resourceName.Pluralize()} with keys '{keyValues.ToCsv()}' exist and prevent deletion.",
        []
    ) {}