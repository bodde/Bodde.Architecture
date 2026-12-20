

using Bodde.Architecture.Domain.Models;
using Bodde.Common.Extensions;

namespace Bodde.Architecture.Domain.Exceptions;

public class ValidationException(params ValidationResult[] errors) 
    : ApplicationException(errors.SelectMany(e => e.Errors).ToCsv(Environment.NewLine))
{
    public ValidationResult[] Errors { get; } = errors;
}
