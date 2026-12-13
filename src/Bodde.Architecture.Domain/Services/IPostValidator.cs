
using Bodde.Architecture.Domain.Models;

namespace Bodde.Architecture.Domain.Services;

public interface IPostValidator<TRequestDto>
{
    Task<ValidationResult> ValidateAsync(TRequestDto requestDto, CancellationToken ct = default);
}
