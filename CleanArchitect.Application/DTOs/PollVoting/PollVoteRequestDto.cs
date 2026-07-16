namespace CleanArchitect.Application.DTOs.PollVoting
{
    public class PollVoteRequestDto
    {
        public Guid PollId { get; set; }
        public List<PollAnswerDto> Answers { get; set; } = new();
    }
}
