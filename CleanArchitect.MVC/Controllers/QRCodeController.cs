using CleanArchitect.Application.Interfaces;
using CleanArchitect.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitect.MVC.Controllers
{
	public class QRCodeController : Controller
	{
		private readonly IQRCodeService _serviceQRCode;

		public QRCodeController(IQRCodeService serviceQRCode)
		{
			_serviceQRCode = serviceQRCode;
		}

		public IActionResult Generate()
		{
			return View();
		}

		[HttpPost]
		public IActionResult Generate(string text)
		{
			var stringImage = _serviceQRCode.Generate(text);
			return Content(stringImage);
		}

		public IActionResult QRCode(FileContentResult fileQRCode)
		{
			return View(fileQRCode);
		}
	}
}