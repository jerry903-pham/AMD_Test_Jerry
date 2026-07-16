using CleanArchitect.Application.DTOs.PollVoting;
using CleanArchitect.Application.Interfaces;
using CleanArchitect.Domain.Entities.PollVoting;
using CleanArchitect.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitect.Infrastructure.Services
{
    public class PollVotingService : IPollVotingService
    {
        private readonly EBikeShopDbContext _context;

        public PollVotingService(EBikeShopDbContext context)
        {
            _context = context;
        }

        public async Task<Poll> CreatePollAsync(PollCreateRequestDto request, string? userId)
        {
            var poll = new Poll
            {
                Title = request.Title,
                Description = request.Description,
                RequireLogin = request.RequireLogin,
                IsAnonymous = request.IsAnonymous,
                StartsAt = request.StartsAt,
                EndsAt = request.EndsAt,
                Status = PollStatus.Scheduled,
                CreatedById = userId,
                UpdatedById = userId,
                Questions = request.Questions
                    .Where(x => !string.IsNullOrWhiteSpace(x.Prompt))
                    .Select((question, index) =>
                    {
                        var questionType = (PollType)question.Type;
                        var options = new List<PollQuestionOption>();

                        if (questionType != PollType.Text)
                        {
                            options = question.Options
                                .Where(x => !string.IsNullOrWhiteSpace(x))
                                .Select((text, optionIndex) => new PollQuestionOption { Text = text.Trim(), DisplayOrder = optionIndex })
                                .ToList();
                        }

                        return new PollQuestion
                        {
                            Prompt = question.Prompt.Trim(),
                            Type = questionType,
                            AllowMultipleChoice = questionType == PollType.MultipleChoice,
                            DisplayOrder = index,
                            Options = options
                        };
                    })
                    .ToList()
            };

            _context.Polls.Add(poll);
            await _context.SaveChangesAsync();
            return poll;
        }

        public async Task<PollDetailDto?> GetPollByIdAsync(Guid id)
        {
            var poll = await _context.Polls
                .AsNoTracking()
                .Include(x => x.Questions)
                .ThenInclude(x => x.Options)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (poll == null)
            {
                return null;
            }

            return new PollDetailDto
            {
                Id = poll.Id,
                Title = poll.Title,
                Description = poll.Description,
                RequireLogin = poll.RequireLogin,
                IsAnonymous = poll.IsAnonymous,
                StartsAt = poll.StartsAt,
                EndsAt = poll.EndsAt,
                Status = poll.Status,
                CreatedById = poll.CreatedById,
                Questions = poll.Questions
                    .OrderBy(x => x.DisplayOrder)
                    .Select(question => new PollQuestionDetailDto
                    {
                        Id = question.Id,
                        Prompt = question.Prompt,
                        Type = (int)question.Type,
                        Options = question.Options
                            .OrderBy(x => x.DisplayOrder)
                            .Select(option => new PollOptionDetailDto
                            {
                                Id = option.Id,
                                Text = option.Text
                            })
                            .ToList()
                    })
                    .ToList()
            };
        }

        public async Task<List<PollDetailDto>> GetActivePollsAsync()
        {
            var now = DateTimeOffset.UtcNow;
            var polls = await _context.Polls
                .AsNoTracking()
                .Include(x => x.Questions)
                .ThenInclude(x => x.Options)
                .Where(x => x.Status == PollStatus.Active && (!x.StartsAt.HasValue || x.StartsAt <= now) && (!x.EndsAt.HasValue || x.EndsAt >= now))
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return polls.Select(poll => new PollDetailDto
            {
                Id = poll.Id,
                Title = poll.Title,
                Description = poll.Description,
                RequireLogin = poll.RequireLogin,
                IsAnonymous = poll.IsAnonymous,
                StartsAt = poll.StartsAt,
                EndsAt = poll.EndsAt,
                Status = poll.Status,
                CreatedById = poll.CreatedById,
                Questions = poll.Questions
                    .OrderBy(x => x.DisplayOrder)
                    .Select(question => new PollQuestionDetailDto
                    {
                        Id = question.Id,
                        Prompt = question.Prompt,
                        Type = (int)question.Type,
                        Options = question.Options
                            .OrderBy(x => x.DisplayOrder)
                            .Select(option => new PollOptionDetailDto
                            {
                                Id = option.Id,
                                Text = option.Text
                            })
                            .ToList()
                    })
                    .ToList()
            }).ToList();
        }

        public async Task<List<PollDetailDto>> GetUserAccessiblePollsAsync(string? userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return new List<PollDetailDto>();
            }

            var now = DateTimeOffset.UtcNow;
            var polls = await _context.Polls
                .AsNoTracking()
                .Include(x => x.Questions)
                .ThenInclude(x => x.Options)
                .Where(x => x.CreatedById == userId || (x.Status == PollStatus.Active && (!x.StartsAt.HasValue || x.StartsAt <= now) && (!x.EndsAt.HasValue || x.EndsAt >= now) && x.Votes.Any(v => v.UserId == userId)))
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return polls.Select(poll => new PollDetailDto
            {
                Id = poll.Id,
                Title = poll.Title,
                Description = poll.Description,
                RequireLogin = poll.RequireLogin,
                IsAnonymous = poll.IsAnonymous,
                StartsAt = poll.StartsAt,
                EndsAt = poll.EndsAt,
                Status = poll.Status,
                CreatedById = poll.CreatedById,
                Questions = poll.Questions
                    .OrderBy(x => x.DisplayOrder)
                    .Select(question => new PollQuestionDetailDto
                    {
                        Id = question.Id,
                        Prompt = question.Prompt,
                        Type = (int)question.Type,
                        Options = question.Options
                            .OrderBy(x => x.DisplayOrder)
                            .Select(option => new PollOptionDetailDto
                            {
                                Id = option.Id,
                                Text = option.Text
                            })
                            .ToList()
                    })
                    .ToList()
            }).ToList();
        }

        public async Task<PollStatsDto?> GetPollStatsAsync(Guid pollId)
        {
            var poll = await _context.Polls
                .AsNoTracking()
                .Include(x => x.Questions.OrderBy(q => q.DisplayOrder))
                    .ThenInclude(q => q.Options.OrderBy(o => o.DisplayOrder))
                        .ThenInclude(o => o.Votes)
                .Include(x => x.Questions)
                    .ThenInclude(q => q.Votes)
                .Include(x => x.Votes)
                .FirstOrDefaultAsync(x => x.Id == pollId);

            if (poll == null)
            {
                return null;
            }

            var totalVotes = GetDistinctResponseCount(poll.Votes);
            var allQuestionStats = new List<PollQuestionStatsDto>();

            foreach (var question in poll.Questions.OrderBy(x => x.DisplayOrder))
            {
                var questionResponseCount = GetDistinctResponseCount(question.Votes);

                if (question.Type == PollType.Text)
                {
                    allQuestionStats.Add(new PollQuestionStatsDto
                    {
                        QuestionId = question.Id,
                        Prompt = question.Prompt,
                        QuestionType = (int)question.Type,
                        TotalResponses = questionResponseCount,
                        TextResponses = question.Votes
                            .Where(v => !string.IsNullOrWhiteSpace(v.ResponseText))
                            .Select(v => v.ResponseText!.Trim())
                            .ToList()
                    });
                    continue;
                }

                var totalSelections = question.Options.Sum(option => option.Votes.Count);
                var questionOptionStats = question.Options
                    .Select(option => new PollOptionStatsDto
                    {
                        OptionId = option.Id,
                        Text = option.Text,
                        VoteCount = option.Votes.Count,
                        Percentage = totalSelections == 0 ? 0 : Math.Round(option.Votes.Count * 100.0 / totalSelections, 1)
                    })
                    .OrderByDescending(x => x.VoteCount)
                    .ThenBy(x => x.Text, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                allQuestionStats.Add(new PollQuestionStatsDto
                {
                    QuestionId = question.Id,
                    Prompt = question.Prompt,
                    QuestionType = (int)question.Type,
                    TotalResponses = questionResponseCount,
                    Options = questionOptionStats
                });
            }

            var optionStats = poll.Questions
                .SelectMany(question => question.Options.Select(option => new PollOptionStatsDto
                {
                    OptionId = option.Id,
                    Text = option.Text,
                    VoteCount = option.Votes.Count,
                    Percentage = totalVotes == 0 ? 0 : Math.Round(option.Votes.Count * 100.0 / totalVotes, 1)
                }))
                .OrderByDescending(x => x.VoteCount)
                .ToList();

            return new PollStatsDto
            {
                PollId = poll.Id,
                Title = poll.Title,
                TotalVotes = totalVotes,
                TotalOptions = optionStats.Count,
                Options = optionStats,
                MostVotedOptionText = optionStats.FirstOrDefault()?.Text,
                MostVotedOptionCount = optionStats.FirstOrDefault()?.VoteCount ?? 0,
                TextResponses = poll.Questions
                    .SelectMany(q => q.Votes
                        .Where(v => !string.IsNullOrWhiteSpace(v.ResponseText))
                        .Select(v => $"{q.Prompt}: {v.ResponseText!.Trim()}"))
                    .ToList(),
                Questions = allQuestionStats,
                Respondents = poll.Votes
                    .Where(v => v.ResponseId != null)
                    .Select(v => v.ResponseId!.Value.ToString())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList()
            };
        }

        private static int GetDistinctResponseCount(IEnumerable<PollVote> votes)
        {
            return votes
                .Select(v => v.ResponseId ?? Guid.Empty)
                .Where(id => id != Guid.Empty)
                .Distinct()
                .Count();
        }

        public async Task<bool> HasUserVotedAsync(Guid pollId, string? userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            return await _context.PollVotes.AnyAsync(v => v.PollId == pollId && v.UserId == userId);
        }

        public async Task<bool> VoteAsync(Guid pollId, IEnumerable<PollAnswerDto> answers, string? userId, string? ipAddress, string? userAgent)
        {
            var poll = await _context.Polls
                .Include(x => x.Questions)
                .ThenInclude(x => x.Options)
                .FirstOrDefaultAsync(x => x.Id == pollId);

            if (poll == null || !poll.IsOpen)
            {
                return false;
            }

            if (poll.RequireLogin && string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            if (answers == null)
            {
                return false;
            }

            var answerList = answers.Where(x => x.QuestionId != Guid.Empty).ToList();
            if (!answerList.Any())
            {
                return false;
            }

            var responseId = Guid.NewGuid();
            foreach (var answer in answerList)
            {
                var question = poll.Questions.FirstOrDefault(x => x.Id == answer.QuestionId);
                if (question == null)
                {
                    return false;
                }

                if (question.Type == PollType.Text)
                {
                    if (string.IsNullOrWhiteSpace(answer.ResponseText))
                    {
                        continue;
                    }

                    _context.PollVotes.Add(new PollVote
                    {
                        PollId = poll.Id,
                        QuestionId = question.Id,
                        ResponseText = answer.ResponseText.Trim(),
                        UserId = userId,
                        IpAddress = ipAddress,
                        UserAgent = userAgent,
                        ResponseId = responseId
                    });
                }
                else
                {
                    var selectedOptions = answer.SelectedOptionIds?.Distinct().ToList() ?? new List<Guid>();
                    if (!selectedOptions.Any())
                    {
                        continue;
                    }

                    if (question.Type == PollType.SingleChoice && selectedOptions.Count != 1)
                    {
                        return false;
                    }

                    foreach (var selectedOptionId in selectedOptions)
                    {
                        var option = question.Options.FirstOrDefault(x => x.Id == selectedOptionId);
                        if (option == null)
                        {
                            return false;
                        }

                        _context.PollVotes.Add(new PollVote
                        {
                            PollId = poll.Id,
                            QuestionId = question.Id,
                            QuestionOptionId = option.Id,
                            UserId = userId,
                            IpAddress = ipAddress,
                            UserAgent = userAgent,
                            ResponseId = responseId
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdatePollAsync(Guid pollId, PollCreateRequestDto request, string? userId)
        {
            var existing = await _context.Polls
                .Include(x => x.Questions)
                .ThenInclude(x => x.Options)
                .FirstOrDefaultAsync(x => x.Id == pollId);

            if (existing == null)
            {
                return false;
            }

            var canEdit = existing.Status == PollStatus.Draft
                || existing.Status == PollStatus.Scheduled
                && (!existing.StartsAt.HasValue || DateTimeOffset.UtcNow < existing.StartsAt.Value);

            if (!canEdit)
            {
                return false;
            }

            existing.Title = request.Title;
            existing.Description = request.Description;
            existing.RequireLogin = request.RequireLogin;
            existing.IsAnonymous = request.IsAnonymous;
            existing.StartsAt = request.StartsAt;
            existing.EndsAt = request.EndsAt;
            existing.Status = PollStatus.Scheduled;
            existing.UpdatedById = userId;
            existing.UpdatedAt = DateTimeOffset.UtcNow;

            _context.RemoveRange(existing.Questions);

            existing.Questions = request.Questions
                .Where(x => !string.IsNullOrWhiteSpace(x.Prompt))
                .Select((question, index) =>
                {
                    var questionType = (PollType)question.Type;
                    var options = new List<PollQuestionOption>();

                    if (questionType != PollType.Text)
                    {
                        options = question.Options
                            .Where(x => !string.IsNullOrWhiteSpace(x))
                            .Select((text, optionIndex) => new PollQuestionOption { Text = text.Trim(), DisplayOrder = optionIndex })
                            .ToList();
                    }

                    return new PollQuestion
                    {
                        PollId = existing.Id,
                        Prompt = question.Prompt.Trim(),
                        Type = questionType,
                        AllowMultipleChoice = questionType == PollType.MultipleChoice,
                        DisplayOrder = index,
                        Options = options
                    };
                })
                .ToList();

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> OpenPollAsync(Guid pollId)
        {
            var poll = await _context.Polls.FirstOrDefaultAsync(x => x.Id == pollId);
            if (poll == null)
            {
                return false;
            }

            if (poll.Status == PollStatus.Active || poll.Status == PollStatus.Closed)
            {
                return false;
            }

            poll.Status = PollStatus.Active;
            poll.StartsAt = DateTimeOffset.UtcNow;
            poll.UpdatedAt = DateTimeOffset.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EndPollAsync(Guid pollId)
        {
            var poll = await _context.Polls.FirstOrDefaultAsync(x => x.Id == pollId);
            if (poll == null)
            {
                return false;
            }

            if (poll.Status == PollStatus.Closed)
            {
                return false;
            }

            poll.Status = PollStatus.Closed;
            poll.EndsAt = DateTimeOffset.UtcNow;
            poll.UpdatedAt = DateTimeOffset.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePollAsync(Guid pollId)
        {
            var poll = await _context.Polls
                .Include(x => x.Questions)
                .ThenInclude(x => x.Options)
                .Include(x => x.Votes)
                .FirstOrDefaultAsync(x => x.Id == pollId);
            if (poll == null)
            {
                return false;
            }

            var pollVotes = await _context.PollVotes.Where(v => v.PollId == pollId).ToListAsync();
            _context.PollVotes.RemoveRange(pollVotes);
            _context.Polls.Remove(poll);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
