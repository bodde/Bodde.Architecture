
using Bodde.Architecture.Domain.Models;

namespace Bodde.Architecture.Domain.Services;

public interface IPostValidator<TRequestDto> : IValidator
{
    Task<ValidationResult> ValidatePostAsync(TRequestDto requestDto, CancellationToken ct = default);
}
