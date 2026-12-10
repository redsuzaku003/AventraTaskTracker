using FluentValidation;
using TaskTracker.Api.Contracts;

namespace TaskTracker.Api.Validators
{
    public sealed class CreateUpdateProjectRequestValidator
     : AbstractValidator<CreateUpdateProjectRequest>
    {
        public CreateUpdateProjectRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .MaximumLength(2000);
        }
    }
}
