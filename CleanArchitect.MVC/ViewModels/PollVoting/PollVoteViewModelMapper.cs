using CleanArchitect.Application.DTOs.PollVoting;

namespace CleanArchitect.MVC.ViewModels.PollVoting
{
    public static class PollVoteViewModelMapper
    {
        public static PollVoteRequestDto ToVoteRequestDto(this PollVoteViewModel model)
        {
            return new PollVoteRequestDto
            {
                PollId = model.PollId,
                Answers = model.Answers
                    .Select(answer => new PollAnswerDto
                    {
                        QuestionId = answer.QuestionId,
                        QuestionType = answer.QuestionType,
                        ResponseText = answer.ResponseText,
                        SelectedOptionIds = answer.SelectedOptionIds
                    })
                    .ToList()
            };
        }
    }
}
