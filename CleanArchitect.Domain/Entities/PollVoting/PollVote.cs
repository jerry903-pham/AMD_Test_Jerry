namespace CleanArchitect.Domain.Entities.PollVoting
{
    public class PollVote
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PollId { get; set; }
        public virtual Poll Poll { get; set; } = null!;
        public Guid? QuestionId { get; set; }
        public virtual PollQuestion? Question { get; set; }
        public Guid? QuestionOptionId { get; set; }
        public virtual PollQuestionOption? QuestionOption { get; set; }
        public Guid? OptionId { get; set; }
        public Guid? ResponseId { get; set; }
        public virtual PollOption? Option { get; set; }
        public string? UserId { get; set; }
        public string? ResponseText { get; set; }
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
