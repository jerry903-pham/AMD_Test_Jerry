using FluentValidation;
using CleanArchitect.MVC.ViewModels.PollVoting;
using CleanArchitect.Domain.Entities.PollVoting;

namespace CleanArchitect.MVC.Validators
{
    public class PollCreateViewModelValidator : AbstractValidator<PollCreateViewModel>
    {
        public PollCreateViewModelValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Tiêu đề Poll là bắt buộc.")
                .MaximumLength(250).WithMessage("Tiêu đề Poll không được vượt quá {MaxLength} ký tự.");

            RuleFor(x => x.Description)
                .MaximumLength(2000).WithMessage("Mô tả Poll không được vượt quá {MaxLength} ký tự.");

            RuleFor(x => x.Questions)
                .NotEmpty().WithMessage("Cần ít nhất một câu hỏi hợp lệ.")
                .Must(qs => qs.Any(question => !string.IsNullOrWhiteSpace(question.Prompt)))
                .WithMessage("Cần ít nhất một câu hỏi hợp lệ.");

            RuleForEach(x => x.Questions).SetValidator(new PollQuestionCreateViewModelValidator());

            RuleFor(x => x.StartsAt)
                .LessThan(x => x.EndsAt)
                .When(x => x.StartsAt.HasValue && x.EndsAt.HasValue)
                .WithMessage("Thời gian bắt đầu phải nhỏ hơn thời gian kết thúc.");
        }
    }
}
