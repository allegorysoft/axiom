using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Allegory.Axiom.Domain.Localization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;

namespace Allegory.Axiom.Application;

public class PagedRequestDto : IValidatableObject
{
    public static int DefaultMaxResultCount { get; set; } = 10;
    public static int MaxMaxResultCount { get; set; } = 1000;

    [Range(0, int.MaxValue)]
    public int SkipCount { get; set; }

    public int MaxResultCount { get; set; } = DefaultMaxResultCount;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MaxResultCount < 1 || MaxResultCount > MaxMaxResultCount)
        {
            var localizer = validationContext.GetRequiredService<IStringLocalizer<LocalizationResource>>();

            yield return new ValidationResult(
                localizer["InvalidMaxResultCount", MaxMaxResultCount],
                [nameof(MaxResultCount)]);
        }
    }
}
