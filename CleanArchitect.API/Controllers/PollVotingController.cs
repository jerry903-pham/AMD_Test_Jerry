using CleanArchitect.Application.DTOs.PollVoting;
using CleanArchitect.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitect.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class PollVotingController : ControllerBase
	{
		private readonly IPollVotingService _pollVotingService;

		public PollVotingController(IPollVotingService pollVotingService)
		{
			_pollVotingService = pollVotingService;
		}

		[HttpGet("active")]
		public async Task<IActionResult> GetActivePolls()
		{
			var polls = await _pollVotingService.GetActivePollsAsync();
			return Ok(polls);
		}

		[HttpGet("my")]
		public async Task<IActionResult> GetMyPolls([FromQuery] string? userId)
		{
			var polls = await _pollVotingService.GetUserAccessiblePollsAsync(userId);
			return Ok(polls);
		}

		[HttpGet("{id:guid}")]
		public async Task<IActionResult> GetById(Guid id)
		{
			var poll = await _pollVotingService.GetPollByIdAsync(id);

			if (poll == null)
				return NotFound();

			return Ok(poll);
		}

		[HttpGet("{id:guid}/stats")]
		public async Task<IActionResult> GetStats(Guid id)
		{
			var stats = await _pollVotingService.GetPollStatsAsync(id);

			if (stats == null)
				return NotFound();

			return Ok(stats);
		}

		[HttpGet("{id:guid}/has-voted")]
		public async Task<IActionResult> HasVoted(
			Guid id,
			[FromQuery] string? userId)
		{
			var voted = await _pollVotingService.HasUserVotedAsync(id, userId);

			return Ok(voted);
		}

		[HttpPost]
		public async Task<IActionResult> Create(
			[FromBody] PollCreateRequestDto request,
			[FromQuery] string? userId)
		{
			var poll = await _pollVotingService.CreatePollAsync(request, userId);

			// Return the DTO representation (same shape as other endpoints) to the client.
			var createdDto = await _pollVotingService.GetPollByIdAsync(poll.Id);

			if (createdDto == null)
			{
				// Fail explicitly if we cannot produce the DTO expected by clients.
				return StatusCode(500, "Failed to load created poll.");
			}

			return CreatedAtAction(
				nameof(GetById),
				new { id = createdDto.Id },
				createdDto);
		}

		[HttpPut("{id:guid}")]
		public async Task<IActionResult> Update(
			Guid id,
			[FromBody] PollCreateRequestDto request,
			[FromQuery] string? userId)
		{
			var success = await _pollVotingService.UpdatePollAsync(id, request, userId);

			if (!success)
				return BadRequest("Unable to update poll.");

			return NoContent();
		}

		[HttpDelete("{id:guid}")]
		public async Task<IActionResult> Delete(Guid id)
		{
			var success = await _pollVotingService.DeletePollAsync(id);

			if (!success)
				return BadRequest("Unable to delete poll.");

			return NoContent();
		}

		[HttpPost("{id:guid}/vote")]
		public async Task<IActionResult> Vote(
			Guid id,
			[FromBody] IEnumerable<PollAnswerDto> answers,
			[FromQuery] string? userId)
		{
			var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
			var userAgent = Request.Headers.UserAgent.ToString();

			var success = await _pollVotingService.VoteAsync(
				id,
				answers,
				userId,
				ipAddress,
				userAgent);

			if (!success)
				return BadRequest("Vote failed.");

			return Ok(new
			{
				message = "Vote submitted successfully."
			});
		}

		[HttpPost("{id:guid}/open")]
		public async Task<IActionResult> Open(Guid id)
		{
			var success = await _pollVotingService.OpenPollAsync(id);

			if (!success)
				return BadRequest("Unable to open poll.");

			return NoContent();
		}

		[HttpPost("{id:guid}/close")]
		public async Task<IActionResult> Close(Guid id)
		{
			var success = await _pollVotingService.EndPollAsync(id);

			if (!success)
				return BadRequest("Unable to close poll.");

			return NoContent();
		}
	}
}