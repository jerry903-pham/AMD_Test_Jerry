using CleanArchitect.Domain.Entities.PollVoting;

namespace CleanArchitect.Application.DTOs.PollVoting
{
    public class PollDetailDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool RequireLogin { get; set; }
        public bool IsAnonymous { get; set; }
        public DateTimeOffset? StartsAt { get; set; }
        public DateTimeOffset? EndsAt { get; set; }
        public PollStatus Status { get; set; } = PollStatus.Active;
        public string? CreatedById { get; set; }
        public List<PollQuestionDetailDto> Questions { get; set; } = new();
    }

    public class PollQuestionDetailDto
    {
        public Guid Id { get; set; }
        public string Prompt { get; set; } = string.Empty;
        public int Type { get; set; }
        public List<PollOptionDetailDto> Options { get; set; } = new();
    }

    public class PollOptionDetailDto
    {
        public Guid Id { get; set; }
        public string Text { get; set; } = string.Empty;
    }
}
