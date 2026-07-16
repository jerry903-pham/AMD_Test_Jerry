using FluentValidation;
using CleanArchitect.MVC.ViewModels.PollVoting;
using CleanArchitect.Domain.Entities.PollVoting;

namespace CleanArchitect.MVC.Validators
{
    public class PollVoteViewModelValidator : AbstractValidator<PollVoteViewModel>
    {
        public PollVoteViewModelValidator()
        {
            RuleFor(x => x.PollId)
                .NotEmpty().WithMessage("PollId là bắt buộc.");

            RuleFor(x => x.Answers)
                .NotNull().WithMessage("Phải có câu trả lời.")
                .Must(answers => answers.Any()).WithMessage("Phải có câu trả lời.");

            RuleForEach(x => x.Answers).SetValidator(new PollAnswerViewModelValidator());
        }
    }
}
