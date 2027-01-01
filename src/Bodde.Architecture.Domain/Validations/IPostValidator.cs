namespace Bodde.Architecture.Domain.Validations;

public interface IPostValidator<TRequestDto> : IValidator
{
    Task<ValidationResult> ValidatePostAsync(TRequestDto requestDto, CancellationToken ct = default);
}
