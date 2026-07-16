using CleanArchitect.Application.DTOs.PollVoting;
using CleanArchitect.Domain.Entities.PollVoting;

namespace CleanArchitect.Application.Interfaces
{
    public interface IPollVotingService
    {
        Task<Poll> CreatePollAsync(PollCreateRequestDto request, string? userId);
        Task<PollDetailDto?> GetPollByIdAsync(Guid id);
        Task<List<PollDetailDto>> GetActivePollsAsync();
        Task<List<PollDetailDto>> GetUserAccessiblePollsAsync(string? userId);
        Task<PollStatsDto?> GetPollStatsAsync(Guid pollId);
        Task<bool> HasUserVotedAsync(Guid pollId, string? userId);
        Task<bool> VoteAsync(Guid pollId, IEnumerable<PollAnswerDto> answers, string? userId, string? ipAddress, string? userAgent);
        Task<bool> UpdatePollAsync(Guid pollId, PollCreateRequestDto request, string? userId);
        Task<bool> OpenPollAsync(Guid pollId);
        Task<bool> EndPollAsync(Guid pollId);
        Task<bool> DeletePollAsync(Guid pollId);
    }
}
