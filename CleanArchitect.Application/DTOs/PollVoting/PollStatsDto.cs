namespace CleanArchitect.Application.DTOs.PollVoting
{
    public class PollStatsDto
    {
        public Guid PollId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int TotalVotes { get; set; }
        public int TotalOptions { get; set; }
        public List<PollOptionStatsDto> Options { get; set; } = new();
        public string? MostVotedOptionText { get; set; }
        public int MostVotedOptionCount { get; set; }
        public List<string> TextResponses { get; set; } = new();
        public List<PollQuestionStatsDto> Questions { get; set; } = new();
        public List<string> Respondents { get; set; } = new();
    }

    public class PollOptionStatsDto
    {
        public Guid OptionId { get; set; }
        public string Text { get; set; } = string.Empty;
        public int VoteCount { get; set; }
        public double Percentage { get; set; }
    }

    public class PollQuestionStatsDto
    {
        public Guid QuestionId { get; set; }
        public string Prompt { get; set; } = string.Empty;
        public int QuestionType { get; set; }
        public int TotalResponses { get; set; }
        public List<PollOptionStatsDto> Options { get; set; } = new();
        public List<string> TextResponses { get; set; } = new();
    }
}
