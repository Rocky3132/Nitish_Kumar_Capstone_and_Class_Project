using Microsoft.AspNetCore.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class SubjectController : Controller
    {
        private readonly StudentContext _context;

        public SubjectController(StudentContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            var subjects = _context.subjects.ToList();
            return View(subjects);
        }


        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(Subject s)
        {
            if (ModelState.IsValid)
            {
                _context.subjects.Add(s);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(s);
        }

        public IActionResult Edit(int id)
        {
            return View(_context.subjects.Find(id));

        }
        [HttpPost]
          public IActionResult Edit(Subject s)
           {

            _context.subjects.Update(s);
            _context.SaveChanges(); 
            return RedirectToAction("Index");

           }
        public IActionResult Delete(int id) {
            return View(_context.subjects.Find(id));
        }
        [HttpPost , ActionName("Delete")]
        public IActionResult Delete(Subject s)
        {
            _context.subjects.Remove(s);
            _context.SaveChanges();
            return RedirectToAction("Index");

        }


    }
}

    

