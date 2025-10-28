using Microsoft.AspNetCore.Mvc;

namespace day2_GradeWeb
{
    public class GradeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Grade_Cal(string name, string id, double score)
        {
            string grade;
            if (score >= 80)
            {
                grade = "A";
            }
            else if (score >= 70)
            {
                grade = "B";
            }
            else if (score >= 60)
            {
                grade = "C";
            }
            else if (score >= 50)
            {
                grade = "D";
            }
            else
            {
                grade = "F";
            }

            ViewBag.Name = name;
            ViewBag.ID = id;
            ViewBag.Score = score;
            ViewBag.Grade = grade;

            return View("Result");
        }
    }
}