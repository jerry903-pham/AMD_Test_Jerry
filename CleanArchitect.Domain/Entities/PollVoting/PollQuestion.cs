namespace CleanArchitect.Domain.Entities.PollVoting
{
    public class PollQuestion
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PollId { get; set; }
        public virtual Poll Poll { get; set; } = null!;
        public string Prompt { get; set; } = string.Empty;
        public PollType Type { get; set; } = PollType.SingleChoice;
        public bool AllowMultipleChoice { get; set; }
        public int DisplayOrder { get; set; }
        public virtual ICollection<PollQuestionOption> Options { get; set; } = new List<PollQuestionOption>();
        public virtual ICollection<PollVote> Votes { get; set; } = new List<PollVote>();
    }
}
