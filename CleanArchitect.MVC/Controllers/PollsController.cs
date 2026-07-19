using CleanArchitect.Application.DTOs.PollVoting;
using CleanArchitect.Application.Interfaces;
using CleanArchitect.Common.Configs;
using CleanArchitect.Domain.Entities.Identity;
using CleanArchitect.Domain.Entities.PollVoting;
using CleanArchitect.MVC.Hubs;
using CleanArchitect.MVC.ViewModels.PollVoting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using System.Text;
using System.Text.Json;

namespace CleanArchitect.MVC.Controllers
{
    public class PollsController : Controller
    {
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly UserManager<EBikeUser> _userManager;
		private readonly IQRCodeService _qrCodeService;
		private readonly IHubContext<PollStatisticsHub> _hubContext;
		private readonly ILogger<PollsController> _logger;

		public PollsController(
			IHttpClientFactory httpClientFactory,
			UserManager<EBikeUser> userManager,
			IQRCodeService qrCodeService,
			IHubContext<PollStatisticsHub> hubContext,
			ILogger<PollsController> logger)
		{
			_httpClientFactory = httpClientFactory;
			_userManager = userManager;
			_qrCodeService = qrCodeService;
			_hubContext = hubContext;
			_logger = logger;
		}

		private static Poll MapToPoll(PollDetailDto? poll)
        {
			if (poll == null)
            {
                return null!;
            }

            return new Poll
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
                    .Select(question => new PollQuestion
                    {
                        Id = question.Id,
                        Prompt = question.Prompt,
                        Type = (PollType)question.Type,
                        Options = question.Options
                            .Select(option => new PollQuestionOption
                            {
                                Id = option.Id,
                                Text = option.Text
                            })
                            .ToList()
                    })
                    .ToList()
            };
        }

        private static List<Poll> MapToPolls(IEnumerable<PollDetailDto> polls)
        {
            return polls.Select(MapToPoll).ToList();
        }

        private static bool IsOwner(Poll poll, string? userId)
        {
            return !string.IsNullOrWhiteSpace(userId) && string.Equals(poll.CreatedById, userId, StringComparison.Ordinal);
        }

        private static bool CanRespondToPoll(Poll poll, DateTimeOffset now)
        {
            return poll.Status == PollStatus.Active
                && (!poll.StartsAt.HasValue || now >= poll.StartsAt.Value)
                && (!poll.EndsAt.HasValue || now <= poll.EndsAt.Value);
        }

        private static bool CanEditPoll(Poll poll, DateTimeOffset now)
        {
            return poll.Status == PollStatus.Draft
                || (poll.Status == PollStatus.Scheduled && (!poll.StartsAt.HasValue || now < poll.StartsAt.Value));
        }

        private static string CreateShortCode(Guid pollId)
        {
            var bytes = Encoding.UTF8.GetBytes(pollId.ToString("D"));
            return Convert.ToBase64String(bytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');
        }

        private static Guid DecodeShortCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return Guid.Empty;
            }

            if (Guid.TryParse(code, out var directGuid))
            {
                return directGuid;
            }

            var normalized = code.Replace("-", "+").Replace("_", "/");
            var padding = 4 - (normalized.Length % 4);
            if (padding < 4)
            {
                normalized += new string('=', padding);
            }

            try
            {
                var bytes = Convert.FromBase64String(normalized);
                var value = Encoding.UTF8.GetString(bytes);
                return Guid.TryParse(value, out var guid) ? guid : Guid.Empty;
            }
            catch
            {
                return Guid.Empty;
            }
        }

        private static string GetRespondentAccessMessage(Poll poll, DateTimeOffset now)
        {
            if (poll.Status == PollStatus.Closed)
            {
                return "This poll has ended.";
            }

            if (poll.Status != PollStatus.Active)
            {
                return "This poll is not yet open.";
            }

            if (poll.StartsAt.HasValue && now < poll.StartsAt.Value)
            {
                return $"This poll is not yet open.\n\nOpening time: {poll.StartsAt.Value.ToLocalTime():dd/MM/yyyy HH:mm}";
            }

            if (poll.EndsAt.HasValue && now > poll.EndsAt.Value)
            {
                return "This poll has ended.";
            }

            return "This poll is currently not receiving responses.";
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
			var client = _httpClientFactory.CreateClient("API");
			List<Poll> polls = new();

			if (user != null)
			{
				var pollDtos = await client.GetFromJsonAsync<List<PollDetailDto>>
					($"api/PollVoting/my?userId={user.Id}");

				polls = MapToPolls(pollDtos ?? new List<PollDetailDto>());
			}
			ViewBag.CurrentUserId = user?.Id;
			return View(polls);
		}

        [Authorize]
        public IActionResult Create()
        {
            var model = new PollCreateViewModel
            {
                Questions = new List<PollQuestionCreateViewModel>
                {
                    new() { Prompt = string.Empty, Type = (int)PollType.SingleChoice, OptionsRaw = string.Empty }
                }
            };
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PollCreateViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            var client = _httpClientFactory.CreateClient("API");
            var validQuestions = new List<PollQuestion>();

            for (var index = 0; index < model.Questions.Count; index++)
            {
                var question = model.Questions[index];
                var prompt = question.Prompt?.Trim();
                if (string.IsNullOrWhiteSpace(prompt))
                {
                    continue;
                }

                var requestedTypeValue = question.Type;
                if (requestedTypeValue <= 0)
                {
                    var postedTypeValue = Request.Form[$"Questions[{index}].Type"].FirstOrDefault();
                    if (int.TryParse(postedTypeValue, out var parsedTypeValue))
                    {
                        requestedTypeValue = parsedTypeValue;
                    }
                }

                var questionType = Enum.IsDefined(typeof(PollType), requestedTypeValue)
                    ? (PollType)requestedTypeValue
                    : PollType.SingleChoice;
                var options = new List<PollQuestionOption>();

                if (questionType != PollType.Text)
                {
                    options = (question.OptionsRaw ?? string.Empty)
                        .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                        .Select((text, optionIndex) => new PollQuestionOption { Text = text.Trim(), DisplayOrder = optionIndex })
                        .Where(x => !string.IsNullOrWhiteSpace(x.Text))
                        .ToList();

                    if (!options.Any())
                    {
                        ModelState.AddModelError($"Questions[{index}].OptionsRaw", "Câu hỏi lựa chọn cần ít nhất một đáp án.");
                        continue;
                    }
                }

                validQuestions.Add(new PollQuestion
                {
                    Prompt = prompt,
                    Type = questionType,
                    AllowMultipleChoice = questionType == PollType.MultipleChoice,
                    DisplayOrder = index,
                    Options = options
                });
            }

            if (string.IsNullOrWhiteSpace(model.Title))
            {
                ModelState.AddModelError(nameof(model.Title), "A poll title is required.");
                return View(model);
            }

            for (var index = 0; index < model.Questions.Count; index++)
            {
                var question = model.Questions[index];
                if (string.IsNullOrWhiteSpace(question.Prompt))
                {
                    ModelState.Remove($"Questions[{index}].Prompt");
                }
            }

            if (!validQuestions.Any())
            {
                ModelState.AddModelError(string.Empty, "At least one valid question is required.");
                return View(model);
            }

            var request = validQuestions
                .Select(question => new PollQuestionCreateRequestDto
                {
                    Prompt = question.Prompt,
                    Type = (int)question.Type,
                    Options = question.Options.Select(option => option.Text).ToList()
                })
                .ToList();

            var createRequest = new PollCreateRequestDto
            {
                Title = model.Title,
                Description = model.Description,
                RequireLogin = model.RequireLogin,
                IsAnonymous = model.IsAnonymous,
                StartsAt = model.StartsAt,
                EndsAt = model.EndsAt,
                Questions = request
            };

			var response = await client.PostAsJsonAsync(
				$"api/PollVoting?userId={user?.Id}",
				createRequest);

			// Diagnostic logging: record response details from API call
			try
			{
				_logger.LogInformation("Create poll API response status: {StatusCode}", response.StatusCode);
				_logger.LogInformation("Create poll API response headers: {Headers}", response.Headers.ToString());
				_logger.LogInformation("Create poll API content type: {ContentType}", response.Content.Headers.ContentType?.ToString());
				var responseBody = await response.Content.ReadAsStringAsync();
				_logger.LogInformation("Create poll API raw body: {Body}", responseBody);

				if (!response.IsSuccessStatusCode)
				{
					ModelState.AddModelError(string.Empty, "Failed to create poll.");
					return View(model);
				}

				// Attempt to deserialize the response into DTO and log JsonException if it occurs
				PollDetailDto? created = null;
				try
				{
					var tmpContent = new StringContent(responseBody ?? string.Empty, Encoding.UTF8, "application/json");
					created = await tmpContent.ReadFromJsonAsync<PollDetailDto>();
				}
				catch (JsonException jex)
				{
					_logger.LogError(jex, "Failed to deserialize PollDetailDto from API response.");
				}

				if (created == null)
				{
					ModelState.AddModelError(string.Empty, "Failed to create poll.");
					return View(model);
				}

				return RedirectToAction(nameof(SharePage), new { id = created.Id });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Unexpected error while processing API response for Create poll.");
				ModelState.AddModelError(string.Empty, "Failed to create poll.");
				return View(model);
			}
        }

		[Authorize]
		public async Task<IActionResult> Edit(Guid id)
		{
			var client = _httpClientFactory.CreateClient("API");

			var pollDto = await client.GetFromJsonAsync<PollDetailDto>(
				$"api/PollVoting/{id}");

			if (pollDto == null)
			{
				return NotFound();
			}

			var poll = MapToPoll(pollDto);
			var user = await _userManager.GetUserAsync(User);

			if (!IsOwner(poll, user?.Id))
			{
				return Forbid();
			}

			if (!CanEditPoll(poll, DateTimeOffset.UtcNow))
			{
				return BadRequest("The poll has been opened and cannot be edited.");
			}

			var model = new PollCreateViewModel
			{
				Id = poll.Id,
				Title = poll.Title,
				Description = poll.Description,
				RequireLogin = poll.RequireLogin,
				IsAnonymous = poll.IsAnonymous,
				StartsAt = poll.StartsAt,
				EndsAt = poll.EndsAt,
				Questions = poll.Questions
					.OrderBy(x => x.DisplayOrder)
					.Select(question => new PollQuestionCreateViewModel
					{
						Id = question.Id,
						Prompt = question.Prompt,
						Type = (int)question.Type,
						OptionsRaw = string.Join("\r\n",
							question.Options
								.OrderBy(x => x.DisplayOrder)
								.Select(x => x.Text))
					})
					.ToList()
			};

			return View(model);
		}

		[HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, PollCreateViewModel model)
        {
			var client = _httpClientFactory.CreateClient("API");

			var pollDto = await client.GetFromJsonAsync<PollDetailDto>($"api/PollVoting/{id}");
            if (pollDto == null)
            {
                return NotFound();
            }

            var poll = MapToPoll(pollDto);
            var user = await _userManager.GetUserAsync(User);
            if (!IsOwner(poll, user?.Id))
            {
                return Forbid();
            }

            if (!CanEditPoll(poll, DateTimeOffset.UtcNow))
            {
                return BadRequest("The poll has been opened and cannot be edited.");
            }

            var validQuestions = new List<PollQuestion>();
            for (var index = 0; index < model.Questions.Count; index++)
            {
                var question = model.Questions[index];
                var prompt = question.Prompt?.Trim();
                if (string.IsNullOrWhiteSpace(prompt))
                {
                    continue;
                }

                var requestedTypeValue = question.Type;
                if (requestedTypeValue <= 0)
                {
                    var postedTypeValue = Request.Form[$"Questions[{index}].Type"].FirstOrDefault();
                    if (int.TryParse(postedTypeValue, out var parsedTypeValue))
                    {
                        requestedTypeValue = parsedTypeValue;
                    }
                }

                var questionType = Enum.IsDefined(typeof(PollType), requestedTypeValue)
                    ? (PollType)requestedTypeValue
                    : PollType.SingleChoice;
                var options = new List<PollQuestionOption>();

                if (questionType != PollType.Text)
                {
                    options = (question.OptionsRaw ?? string.Empty)
                        .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                        .Select((text, optionIndex) => new PollQuestionOption { Text = text.Trim(), DisplayOrder = optionIndex })
                        .Where(x => !string.IsNullOrWhiteSpace(x.Text))
                        .ToList();

                    if (!options.Any())
                    {
                        ModelState.AddModelError($"Questions[{index}].OptionsRaw", "The choice question needs at least one answer.");
                        continue;
                    }
                }

                validQuestions.Add(new PollQuestion
                {
                    Id = question.Id,
                    Prompt = prompt,
                    Type = questionType,
                    AllowMultipleChoice = questionType == PollType.MultipleChoice,
                    DisplayOrder = index,
                    Options = options
                });
            }

            if (string.IsNullOrWhiteSpace(model.Title))
            {
                ModelState.AddModelError(nameof(model.Title), "The poll title is required.");
                return View(model);
            }

            for (var index = 0; index < model.Questions.Count; index++)
            {
                var question = model.Questions[index];
                if (string.IsNullOrWhiteSpace(question.Prompt))
                {
                    ModelState.Remove($"Questions[{index}].Prompt");
                }
            }

            if (!validQuestions.Any())
            {
                ModelState.AddModelError(string.Empty, "At least one valid question is required.");
                return View(model);
            }

            var request = validQuestions
                .Select(question => new PollQuestionCreateRequestDto
                {
                    Prompt = question.Prompt,
                    Type = (int)question.Type,
                    Options = question.Options.Select(option => option.Text).ToList()
                })
                .ToList();

            var updateRequest = new PollCreateRequestDto
            {
                Title = model.Title,
                Description = model.Description,
                RequireLogin = model.RequireLogin,
                IsAnonymous = model.IsAnonymous,
                StartsAt = model.StartsAt,
                EndsAt = model.EndsAt,
                Questions = request
            };

			var response = await client.PutAsJsonAsync($"api/PollVoting/{id}?userId={user?.Id}",updateRequest);

			if (!response.IsSuccessStatusCode)
			{
				TempData["Error"] = "This poll cannot be edited in its current state.";
				return RedirectToAction(nameof(Details), new { id });
			}

			TempData["Success"] = "Poll has been updated.";
			return RedirectToAction(nameof(Details), new { id });
		}

        [Authorize]
        [HttpGet("Polls/SharePage/{id:guid}")]
        public async Task<IActionResult> SharePage(Guid id)
        {
			var client = _httpClientFactory.CreateClient("API");

			var pollDto = await client.GetFromJsonAsync<PollDetailDto>(
				$"api/PollVoting/{id}");
			if (pollDto == null)
            {
                return NotFound();
            }

            var poll = MapToPoll(pollDto);
            var user = await _userManager.GetUserAsync(User);
            if (!IsOwner(poll, user?.Id))
            {
                return Forbid();
            }

            var shortCode = CreateShortCode(poll.Id);
            var shareUrl = UriHelper.BuildAbsolute(
                Request.Scheme,
                Request.Host,
                Request.PathBase,
                Url.Action("Share", "Polls", new { code = shortCode }));

            var qrBase64 = _qrCodeService.Generate(shareUrl);

            ViewBag.ShareUrl = shareUrl;
            ViewBag.QrCodeBase64 = qrBase64;
            return View(poll);
        }

		[HttpPost]
		[Authorize]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Open(Guid id)
		{
			var client = _httpClientFactory.CreateClient("API");

			var pollDto = await client.GetFromJsonAsync<PollDetailDto>(
				$"api/PollVoting/{id}");

			if (pollDto == null)
			{
				return NotFound();
			}

			var poll = MapToPoll(pollDto);
			var user = await _userManager.GetUserAsync(User);

			if (!IsOwner(poll, user?.Id))
			{
				return Forbid();
			}

			var response = await client.PostAsync(
				$"api/PollVoting/{id}/open",
				null);

			if (!response.IsSuccessStatusCode)
			{
				TempData["Error"] = "Poll cannot be opened in its current state.";
			}
			else
			{
				TempData["Success"] = "The poll has been opened.";
			}

			return RedirectToAction(nameof(Details), new { id });
		}

		[HttpPost]
		[Authorize]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> End(Guid id)
		{
			var client = _httpClientFactory.CreateClient("API");

			var pollDto = await client.GetFromJsonAsync<PollDetailDto>(
				$"api/PollVoting/{id}");

			if (pollDto == null)
			{
				return NotFound();
			}

			var poll = MapToPoll(pollDto);
			var user = await _userManager.GetUserAsync(User);

			if (!IsOwner(poll, user?.Id))
			{
				return Forbid();
			}

			var response = await client.PostAsync(
				$"api/PollVoting/{id}/close",
				null);

			if (!response.IsSuccessStatusCode)
			{
				TempData["Error"] = "Poll cannot be closed in its current state.";
			}
			else
			{
				TempData["Success"] = "The poll has been closed.";
			}

			return RedirectToAction(nameof(Details), new { id });
		}

		[HttpPost]
		[Authorize]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(Guid id)
		{
			var client = _httpClientFactory.CreateClient("API");

			var pollDto = await client.GetFromJsonAsync<PollDetailDto>(
				$"api/PollVoting/{id}");

			if (pollDto == null)
			{
				return NotFound();
			}

			var poll = MapToPoll(pollDto);
			var user = await _userManager.GetUserAsync(User);

			if (!IsOwner(poll, user?.Id))
			{
				return Forbid();
			}

			var response = await client.DeleteAsync(
				$"api/PollVoting/{id}");

			if (!response.IsSuccessStatusCode)
			{
				return NotFound();
			}

			TempData["Success"] = "The poll has been deleted.";
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Details(Guid id)
		{
			var client = _httpClientFactory.CreateClient("API");

			var pollDto = await client.GetFromJsonAsync<PollDetailDto>(
				$"api/PollVoting/{id}");

			if (pollDto == null)
			{
				return NotFound();
			}

			var poll = MapToPoll(pollDto);
			var user = await _userManager.GetUserAsync(User);

			var isOwner = IsOwner(poll, user?.Id);

			var stats = isOwner
				? await client.GetFromJsonAsync<PollStatsDto>(
					$"api/PollVoting/{id}/stats")
				: null;

			var shortCode = CreateShortCode(poll.Id);

			var shareUrl = UriHelper.BuildAbsolute(
				Request.Scheme,
				Request.Host,
				Request.PathBase,
				Url.Action("Share", "Polls", new { code = shortCode }));

			ViewBag.ShareUrl = shareUrl;
			ViewBag.QrCodeBase64 = _qrCodeService.Generate(shareUrl);
			ViewBag.Stats = stats;
			ViewBag.IsOwner = isOwner;

			return View(poll);
		}

		public async Task<IActionResult> Vote(Guid id)
		{
			var client = _httpClientFactory.CreateClient("API");

			var pollDto = await client.GetFromJsonAsync<PollDetailDto>(
				$"api/PollVoting/{id}");

			if (pollDto == null)
			{
				return NotFound();
			}

			var poll = MapToPoll(pollDto);
			var user = await _userManager.GetUserAsync(User);

			if (poll.RequireLogin && user == null)
			{
				TempData["Error"] = "This poll requires you to log in before replying.";
				return RedirectToAction("Login", "Authentication");
			}

			if (IsOwner(poll, user?.Id))
			{
				ViewBag.IsOwner = true;
				ViewBag.IsPreview = true;
				ViewBag.AccessMessage = "Preview Mode. This is the preview mode. The poll is not yet open to participants.";
				return View(poll);
			}

			var now = DateTimeOffset.UtcNow;
			if (!CanRespondToPoll(poll, now))
			{
				ViewBag.CanParticipate = false;
				ViewBag.AccessMessage = GetRespondentAccessMessage(poll, now);
				return View(poll);
			}

			var answeredCookie = Request.Cookies[$"PollAnswered_{id}"];

			var alreadyVoted = await client.GetFromJsonAsync<bool>(
				$"api/PollVoting/{id}/has-voted?userId={user?.Id}");

			if (!string.IsNullOrWhiteSpace(answeredCookie) || alreadyVoted)
			{
				ViewBag.AlreadyVoted = true;
				return View(poll);
			}

			ViewBag.CanParticipate = true;
			return View(poll);
		}

		[HttpGet("Polls/Share/{code?}")]
		public async Task<IActionResult> Share(string? code)
		{
			if (string.IsNullOrWhiteSpace(code))
			{
				return NotFound();
			}

			var pollId = DecodeShortCode(code);
			if (pollId == Guid.Empty)
			{
				return NotFound();
			}

			var client = _httpClientFactory.CreateClient("API");

			var pollDto = await client.GetFromJsonAsync<PollDetailDto>(
				$"api/PollVoting/{pollId}");

			if (pollDto == null)
			{
				Response.Headers["X-Debug-Share"] = $"PollNotFound:{pollId}";
				return NotFound();
			}

			var poll = MapToPoll(pollDto);
			var user = await _userManager.GetUserAsync(User);

			if (poll.RequireLogin && user == null)
			{
				TempData["Error"] = "This poll requires you to log in before replying.";
				return RedirectToAction("Login", "Authentication");
			}

			return RedirectToAction(nameof(Vote), new { id = poll.Id });
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[EnableRateLimiting(AppConstants.PollVoteLimitName)]
		public async Task<IActionResult> Vote(PollVoteViewModel model)
		{
			var client = _httpClientFactory.CreateClient("API");

			var user = await _userManager.GetUserAsync(User);

			var pollDto = await client.GetFromJsonAsync<PollDetailDto>(
				$"api/PollVoting/{model.PollId}");

			if (pollDto == null)
			{
				return NotFound();
			}

			var poll = MapToPoll(pollDto);

			if (poll == null)
			{
				return NotFound();
			}

			if (poll.RequireLogin && user == null)
			{
				TempData["Error"] = "This poll requires you to log in before replying.";
				return RedirectToAction("Login", "Authentication");
			}

			if (IsOwner(poll, user?.Id))
			{
				TempData["Info"] = "Owners cannot send feedback to their own polls.";
				return RedirectToAction(nameof(Details), new { id = model.PollId });
			}

			if (!CanRespondToPoll(poll, DateTimeOffset.UtcNow))
			{
				TempData["Error"] = GetRespondentAccessMessage(poll, DateTimeOffset.UtcNow);
				return RedirectToAction(nameof(Vote), new { id = model.PollId });
			}

			var answeredCookie = Request.Cookies[$"PollAnswered_{model.PollId}"];

			var alreadyVoted =
				await client.GetFromJsonAsync<bool>(
					$"api/PollVoting/{model.PollId}/has-voted?userId={user?.Id}")
				|| !string.IsNullOrWhiteSpace(answeredCookie);

			if (!ModelState.IsValid)
			{
				ViewBag.CanParticipate = true;
				return View(poll);
			}

			if (alreadyVoted)
			{
				TempData["Info"] = "You have already submitted a response for this poll.";
				return RedirectToAction(nameof(Details), new { id = model.PollId });
			}

			var voteRequest = model.ToVoteRequestDto();

			var response = await client.PostAsJsonAsync(
				$"api/PollVoting/{model.PollId}/vote?userId={user?.Id}",
				voteRequest.Answers);

			if (!response.IsSuccessStatusCode)
			{
				TempData["Error"] = "Failed to submit response. Please check the poll's open time and login requirements.";
			}
			else
			{
				Response.Cookies.Append($"PollAnswered_{model.PollId}", "true", new CookieOptions
				{
					HttpOnly = true,
					SameSite = SameSiteMode.Lax,
					Expires = DateTimeOffset.UtcNow.AddYears(1)
				});

				var stats = await client.GetFromJsonAsync<PollStatsDto>(
					$"api/PollVoting/{model.PollId}/stats");

				if (stats != null)
				{
					await _hubContext.Clients
						.Group($"pollstats-{model.PollId}")
						.SendAsync("PollStatisticsUpdated", stats);
				}

				TempData["Success"] = "Feedback submitted successfully.";
			}

			return RedirectToAction(nameof(Vote), new { id = model.PollId });
		}

		[Authorize]
		public async Task<IActionResult> Statistics(Guid id)
		{
			var client = _httpClientFactory.CreateClient("API");

			var poll = await client.GetFromJsonAsync<PollDetailDto>(
				$"api/PollVoting/{id}");

			if (poll == null)
			{
				return NotFound();
			}

			var user = await _userManager.GetUserAsync(User);

			if (poll.CreatedById != user?.Id)
			{
				return Forbid();
			}

			// Diagnostic: fetch raw response and log before deserializing
			try
			{
				var statsResponse = await client.GetAsync($"api/PollVoting/{id}/stats");
				_logger.LogInformation("Stats API response status: {StatusCode}", statsResponse.StatusCode);
				var statsRaw = await statsResponse.Content.ReadAsStringAsync();
				_logger.LogInformation("Stats API raw JSON: {Json}", statsRaw);

				PollStatsDto? stats = null;
				try
				{
					var tmp = new StringContent(statsRaw ?? string.Empty, Encoding.UTF8, "application/json");
					stats = await tmp.ReadFromJsonAsync<PollStatsDto>();
				}
				catch (JsonException jex)
				{
					_logger.LogError(jex, "Failed to deserialize PollStatsDto from API response.");
				}

				ViewBag.IsOwner = true;
				ViewBag.PollId = id;

				return View(stats);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Unexpected error while fetching stats from API.");
				return StatusCode(500);
			}
		}

		[Authorize]
		public async Task<IActionResult> Stats(Guid id)
		{
			var client = _httpClientFactory.CreateClient("API");

			var poll = await client.GetFromJsonAsync<PollDetailDto>(
				$"api/PollVoting/{id}");

			if (poll == null)
			{
				return NotFound();
			}

			var user = await _userManager.GetUserAsync(User);

			if (poll.CreatedById != user?.Id)
			{
				return Forbid();
			}

			var stats = await client.GetFromJsonAsync<PollStatsDto>(
				$"api/PollVoting/{id}/stats");

			return PartialView("_StatsPartial", stats);
		}
	}
}
