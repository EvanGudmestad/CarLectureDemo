using CarLectureDemo.Agents;
using CarLectureDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarLectureDemo.Controllers
{
    public class CarsController : Controller
    {
        private readonly CarContext _context;
        private readonly CarGuruAgent _carGuru;

        public CarsController(CarContext context, CarGuruAgent carGuru)
        {
            _context = context;
            _carGuru = carGuru;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.Cars.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if(id == null || _context.Cars == null)
            {
                return NotFound();
            }
            //var car = await _context.Cars
            //    .FirstOrDefaultAsync(c=> c.CarId == id);
            var car = await _context.Cars
                .Include(c => c.CarDetails)
                .FirstOrDefaultAsync(c => c.CarId == id);

            if (car == null)
            {
                return NotFound();
            }
            return View(car);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var car = await _context.Cars
                .FirstOrDefaultAsync(m => m.CarId == id);
            if (car == null)
            {
                return NotFound();
            }
            return View(car);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car != null)
            {
                _context.Cars.Remove(car);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");


        }

        [HttpGet]
        public async Task<IActionResult> AddEdit(int id=0)
        {
            if (id == 0)
                //New Car Operation
                return View(new Car() { Year = 2026 });
            else
            {
                //Edit Car Operation
                return View(await _context.Cars.FindAsync(id));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddEdit(Car c)
        {
            if (ModelState.IsValid)
            {
                if (c.CarId == 0)
                {
                    //New Car Operation
                    _context.Cars.Add(c);
                }
                else
                {
                    //Edit Car Operation
                    _context.Cars.Update(c);
                }
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(c);
        }

        [HttpPost]
        public async Task<IActionResult> AskCarGuru([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
                return BadRequest(new { error = "Question is required" });

            var answer = await _carGuru.AskAsync(request.Question);
            return Json(new { answer });
        }
        public record ChatRequest(string Question);

    }


}
