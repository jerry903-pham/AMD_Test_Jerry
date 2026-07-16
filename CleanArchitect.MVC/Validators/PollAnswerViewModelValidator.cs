using FluentValidation;
using CleanArchitect.MVC.ViewModels.PollVoting;
using CleanArchitect.Domain.Entities.PollVoting;

namespace CleanArchitect.MVC.Validators
{
    public class PollAnswerViewModelValidator : AbstractValidator<PollAnswerViewModel>
    {
        public PollAnswerViewModelValidator()
        {
            RuleFor(x => x.QuestionId)
                .NotEmpty().WithMessage("QuestionId là bắt buộc.");

            RuleFor(x => x.QuestionType)
                .Must(type => Enum.IsDefined(typeof(PollType), type))
                .WithMessage("Loại câu hỏi không hợp lệ.");

            When(x => x.QuestionType == (int)PollType.Text, () =>
            {
                RuleFor(x => x.ResponseText)
                    .NotEmpty().WithMessage("Câu trả lời văn bản là bắt buộc.")
                    .MaximumLength(2000).WithMessage("Câu trả lời không được vượt quá {MaxLength} ký tự.");
            });

            When(x => x.QuestionType == (int)PollType.SingleChoice || x.QuestionType == (int)PollType.MultipleChoice, () =>
            {
                RuleFor(x => x.SelectedOptionIds)
                    .NotNull().WithMessage("Phải chọn ít nhất một đáp án.")
                    .Must(ids => ids != null && ids.Any()).WithMessage("Phải chọn ít nhất một đáp án.");
            });
        }
    }
}
