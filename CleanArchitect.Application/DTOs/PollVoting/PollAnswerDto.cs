namespace CleanArchitect.Application.DTOs.PollVoting
{
    public class PollAnswerDto
    {
        public Guid QuestionId { get; set; }
        public int QuestionType { get; set; }
        public string? ResponseText { get; set; }
        public List<Guid> SelectedOptionIds { get; set; } = new List<Guid>();
    }
}
