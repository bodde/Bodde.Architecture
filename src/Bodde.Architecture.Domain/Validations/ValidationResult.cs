using Bodde.Common.Extensions;

namespace Bodde.Architecture.Domain.Validations;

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

public class ValidationErrorRelatedResourcesExist<TKey>(string resourceName, TKey[] keyValues)
    : ValidationError(
        ValidationErrorCodes.RelatedResourcesExist,
        $"{resourceName.Pluralize()} with keys '{keyValues.ToCsv()}' exist and prevent deletion.",
        []
    ) {}

public class ValidationErrorInvalidOperation(string message)
    : ValidationError(ValidationErrorCodes.InvalidOperation, message) {}