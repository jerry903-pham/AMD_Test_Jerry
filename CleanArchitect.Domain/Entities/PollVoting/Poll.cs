namespace CleanArchitect.Domain.Entities.PollVoting
{
    public class Poll
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public PollType Type { get; set; } = PollType.SingleChoice;
        public PollStatus Status { get; set; } = PollStatus.Active;
        public bool AllowMultipleChoice { get; set; }
        public bool RequireLogin { get; set; }
        public bool IsAnonymous { get; set; }
        public DateTimeOffset? StartsAt { get; set; }
        public DateTimeOffset? EndsAt { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt { get; set; }
        public string? CreatedById { get; set; }
        public string? UpdatedById { get; set; }
        public virtual ICollection<PollOption> Options { get; set; } = new List<PollOption>();
        public virtual ICollection<PollQuestion> Questions { get; set; } = new List<PollQuestion>();
        public virtual ICollection<PollVote> Votes { get; set; } = new List<PollVote>();

        public bool IsOpen => Status == PollStatus.Active && (!StartsAt.HasValue || DateTimeOffset.UtcNow >= StartsAt.Value) && (!EndsAt.HasValue || DateTimeOffset.UtcNow <= EndsAt.Value);
        public int TotalVotes => Votes.Count;
    }
}
