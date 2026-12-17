using AllamaShibliQuiz.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AllamaShibliQuiz.Controllers
{
    public class ResultController : Controller
    {
        private readonly IWebHostEnvironment _environment;

        // Season 3 results are published per exam centre (wwwroot/results/2026/{id}.pdf).
        private static readonly (int Id, string Name)[] Centres2026 =
        {
            (3, "Khalid Bin Waleed Public School, Mohammadpur"),
            (4, "M.I. Naseerul Uloom, Khutahna"),
            (5, "Al Farooq Public School, Khutahna"),
            (7, "Mirza Study Center, City Azamgarh"),
            (8, "Al Ameen National School, Mangrawan"),
            (9, "Sheikh Masood Inter College, Phariha"),
            (10, "Iqra Public Junior High School, Gauri"),
            (16, "Iqra Public School, Mundiyar"),
            (18, "Rafi Memorial English School, Mahul"),
            (19, "Huda Milli School, Azamgarh"),
            (20, "Mother Basra Public School, Nandawn"),
            (21, "Moral Public School, Chittepur"),
            (23, "Shibli National Girls Inter College, Azamgarh")
        };

        public ResultController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Centres = Centres2026;
            return View(new ResultViewModel { Year = 2026 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ResultViewModel result)
        {
            ViewBag.Centres = Centres2026;

            if (result.Year == 2026)
            {
                var centre = Centres2026.FirstOrDefault(c => c.Id == result.ExamCentreId);
                if (centre.Id > 0)
                {
                    var path = Path.Combine(_environment.WebRootPath, "results", "2026", $"{centre.Id}.pdf");
                    if (System.IO.File.Exists(path))
                    {
                        var fileName = $"ASNBB_2026_Result_{SanitizeFileName(centre.Name)}.pdf";
                        return PhysicalFile(path, "application/pdf", fileName);
                    }
                }
            }
            else if (result.Year == 2024 && result.Class is >= 6 and <= 12)
            {
                var path = Path.Combine(_environment.WebRootPath, "results", "2024", $"result_{result.Class}.pdf");
                if (System.IO.File.Exists(path))
                {
                    return PhysicalFile(path, "application/pdf", $"ASNBB_2024_Result_Class_{result.Class}.pdf");
                }
            }

            ViewBag.NotFound = true;
            return View(result);
        }

        private static string SanitizeFileName(string name)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var cleaned = new string(name.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray());
            return string.Join("_", cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
