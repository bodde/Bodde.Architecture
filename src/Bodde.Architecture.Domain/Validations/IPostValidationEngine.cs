
using Bodde.Architecture.Domain.Models;

namespace Bodde.Architecture.Domain.Validations;

public interface IPostValidationEngine<TRequestDto>
{
    Task<ValidationResult> ValidateAsync(TRequestDto dto, CancellationToken ct = default);

    Task ValidateOrThrowAsync(TRequestDto dto, CancellationToken ct = default);
}
