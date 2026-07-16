namespace CleanArchitect.Domain.Entities.PollVoting
{
    public enum PollType
    {
        YesNo = 1,
        SingleChoice = 2,
        MultipleChoice = 3,
        Text = 4
    }

    public enum PollStatus
    {
        Draft = 1,
        Scheduled = 2,
        Active = 3,
        Closed = 4
    }
}
