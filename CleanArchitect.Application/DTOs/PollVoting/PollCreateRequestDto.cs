namespace CleanArchitect.Application.DTOs.PollVoting
{
    public class PollCreateRequestDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool RequireLogin { get; set; }
        public bool IsAnonymous { get; set; }
        public DateTimeOffset? StartsAt { get; set; }
        public DateTimeOffset? EndsAt { get; set; }
        public List<PollQuestionCreateRequestDto> Questions { get; set; } = new();
    }

    public class PollQuestionCreateRequestDto
    {
        public string Prompt { get; set; } = string.Empty;
        public int Type { get; set; }
        public List<string> Options { get; set; } = new();
    }
}
