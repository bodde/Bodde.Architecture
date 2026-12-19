using System;
using Bodde.Architecture.Domain.Models;

namespace Bodde.Architecture.Domain.Services;

public interface IPutValidationEngine<TRequestDto, TEntity>
{
    Task<ValidationResult> ValidateAsync(TRequestDto requestDto, TEntity entity);

    Task ValidateOrThrowAsync(TRequestDto requestDto, TEntity entity);
}
