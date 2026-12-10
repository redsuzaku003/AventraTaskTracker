using TaskTracker.Api.Contracts;
using FluentValidation;

namespace TaskTracker.Api.Validators
{
    public sealed class CreateUpdateTaskItemRequestValidator
    : AbstractValidator<CreateUpdateTaskItemRequest>
    {
        public CreateUpdateTaskItemRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(2000);

            RuleFor(x => x.AssignedUserId)
                .GreaterThan(0)
                .When(x => x.AssignedUserId.HasValue);
        }
    }

    public sealed class AssignUserRequestValidator
    : AbstractValidator<AssignUserRequest>
    {
        public AssignUserRequestValidator()
        {
            RuleFor(x => x.AssignedUserId)
                .NotEmpty()
                .GreaterThan(0);
        }
    }
}
