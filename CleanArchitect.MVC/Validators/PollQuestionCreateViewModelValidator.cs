using FluentValidation;
using CleanArchitect.MVC.ViewModels.PollVoting;
using CleanArchitect.Domain.Entities.PollVoting;

namespace CleanArchitect.MVC.Validators
{
    public class PollQuestionCreateViewModelValidator : AbstractValidator<PollQuestionCreateViewModel>
    {
        public PollQuestionCreateViewModelValidator()
        {
            RuleFor(x => x.Prompt)
                .NotEmpty().WithMessage("Câu hỏi là bắt buộc.")
                .MaximumLength(1000).WithMessage("Câu hỏi không được vượt quá {MaxLength} ký tự.");

            RuleFor(x => x.Type)
                .Must(type => type == (int)PollType.YesNo || type == (int)PollType.SingleChoice || type == (int)PollType.MultipleChoice || type == (int)PollType.Text)
                .WithMessage("Loại câu hỏi không hợp lệ.");
        }
    }
}
