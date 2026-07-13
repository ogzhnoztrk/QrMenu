using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QRCoder;

using System.IO;


namespace QM.WebDashboard.Controllers
{
    [Authorize]
    public class QrController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Generate(string url)
        {
            if (string.IsNullOrEmpty(url))
                return BadRequest();

            using var qrGenerator = new QRCodeGenerator();
            using var qrData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
            var qrCode = new PngByteQRCode(qrData);

            byte[] qrBytes = qrCode.GetGraphic(20);

            string base64 = Convert.ToBase64String(qrBytes);

            return Json(new { image = base64 });
        }


    }
}
