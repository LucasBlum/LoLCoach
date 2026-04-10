using FluentValidation;
using LoLCoach.Summoner.Application.Commands;

namespace LoLCoach.Summoner.Application.Validators
{
    public class AnalyzeSummonerCommandValidator : AbstractValidator<AnalyzeSummonerCommand>
    {
        private static readonly string[] ValidRegions =
        {
        "br1", "eun1", "euw1", "jp1", "kr", "la1", "la2", "na1", "oc1", "ru", "tr1"
    };

        public AnalyzeSummonerCommandValidator()
        {
            RuleFor(x => x.GameName)
                .NotEmpty()
                .WithMessage("Game name is required")
                .MaximumLength(100);

            RuleFor(x => x.TagLine)
                .NotEmpty()
                .WithMessage("Tag line is required")
                .MaximumLength(10)
                .Matches("^[a-zA-Z0-9]+$")
                .WithMessage("Tag line must be alphanumeric");

            RuleFor(x => x.Region)
                .NotEmpty()
                .Must(BeValidRegion)
                .WithMessage($"Region must be one of: {string.Join(", ", ValidRegions)}");

            RuleFor(x => x.MatchCount)
                .InclusiveBetween(1, 50);
        }

        private bool BeValidRegion(string region)
        {
            return ValidRegions.Contains(region.ToLower());
        }
    }
}
