using CleanArchitect.Application.DTOs.PollVoting;
using CleanArchitect.MVC.ViewModels.PollVoting;

namespace CleanArchitect.MVC.ViewModels.PollVoting
{
    public static class PollCreateViewModelMapper
    {
        public static PollCreateRequestDto ToCreateRequestDto(this PollCreateViewModel model)
        {
            return new PollCreateRequestDto
            {
                Title = model.Title,
                Description = model.Description,
                RequireLogin = model.RequireLogin,
                IsAnonymous = model.IsAnonymous,
                StartsAt = model.StartsAt,
                EndsAt = model.EndsAt,
                Questions = model.Questions
                    .Where(q => !string.IsNullOrWhiteSpace(q.Prompt))
                    .Select(q => new PollQuestionCreateRequestDto
                    {
                        Prompt = q.Prompt?.Trim() ?? string.Empty,
                        Type = q.Type,
                        Options = (q.OptionsRaw ?? string.Empty)
                            .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(option => option.Trim())
                            .Where(option => !string.IsNullOrWhiteSpace(option))
                            .ToList()
                    })
                    .ToList()
            };
        }
    }
}
