using AllamaShibliQuiz.Models.RequestModels;
using Microsoft.AspNetCore.Mvc;

namespace AllamaShibliQuiz.Controllers
{
    public class AnswerKeyController : Controller
    {
        private static readonly int[] ValidPaperCodes = { 2126, 2226 };
        private static readonly int[] ValidClasses = { 6, 7, 8, 9, 10, 11, 12 };
        private static readonly string[] ValidSeries = { "A", "B", "C", "D" };

        private readonly IWebHostEnvironment _environment;

        public AnswerKeyController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(AnswerKeyRequestModel request)
        {
            var series = request.Series?.Trim().ToUpperInvariant();

            if (ModelState.IsValid
                && ValidPaperCodes.Contains(request.PaperCode)
                && ValidClasses.Contains(request.Class)
                && series != null && ValidSeries.Contains(series))
            {
                var path = ResolveAnswerKeyPath(request.PaperCode, request.Class, series);
                if (path != null)
                {
                    return PhysicalFile(path, "application/pdf", Path.GetFileName(path));
                }
            }

            ViewBag.NotFound = true;
            return View(request);
        }

        // File names are not fully consistent (e.g. "Class_6_..." vs "Class_6th_..."), so try both.
        private string? ResolveAnswerKeyPath(int paperCode, int classNumber, string series)
        {
            var folder = Path.Combine(_environment.WebRootPath, "answer_key");
            var candidates = new[]
            {
                $"Class_{classNumber}th_Series_{series}_Paper_Code_{paperCode}_Answer_Key.pdf",
                $"Class_{classNumber}_Series_{series}_Paper_Code_{paperCode}_Answer_Key.pdf"
            };

            return candidates
                .Select(name => Path.Combine(folder, name))
                .FirstOrDefault(System.IO.File.Exists);
        }
    }
}
