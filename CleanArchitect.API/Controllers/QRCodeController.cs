using CleanArchitect.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitect.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class QRCodeController : ControllerBase
	{
		private readonly IQRCodeService _qrCodeService;

		public QRCodeController(IQRCodeService qrCodeService)
		{
			_qrCodeService = qrCodeService;
		}

		// POST: api/QRCode
		[HttpPost]
		public IActionResult Generate([FromBody] string text)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				return BadRequest("Text is required.");
			}

			var qrCode = _qrCodeService.Generate(text);

			return Ok(new
			{
				qrCode
			});
		}
	}
}