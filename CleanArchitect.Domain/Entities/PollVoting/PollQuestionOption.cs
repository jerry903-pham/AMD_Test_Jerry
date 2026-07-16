namespace CleanArchitect.Domain.Entities.PollVoting
{
    public class PollQuestionOption
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid QuestionId { get; set; }
        public virtual PollQuestion Question { get; set; } = null!;
        public string Text { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public virtual ICollection<PollVote> Votes { get; set; } = new List<PollVote>();
    }
}
