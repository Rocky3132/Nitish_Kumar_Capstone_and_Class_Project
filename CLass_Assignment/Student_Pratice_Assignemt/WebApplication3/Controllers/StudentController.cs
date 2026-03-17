using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class StudentController : Controller
    {
        private readonly StudentContext _context;

        public StudentController(StudentContext context)
        {
            _context = context;
        }

        
        public IActionResult Index()
        {
            var students = _context.students
                .Include(s => s.Parent)
                .Include(s => s.Subject)
                .ToList();

            return View(students);
        }

      
        public IActionResult Create()
        {
            ViewBag.Parentid = new SelectList(_context.parents, "Id", "Name");
            ViewBag.Subjectid = new SelectList(_context.subjects, "Id", "Name");
            return View();
        }

        [HttpPost]
       
        public IActionResult Create(Student s)
        {
            if (ModelState.IsValid)
            {
                _context.students.Add(s);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }else
            {
                return View();
            }

        }

        public IActionResult Edit(int id)
        {
            var student = _context.students.Find(id);
            ViewBag.Parentid = new SelectList(_context.parents, "Id", "Name");
            ViewBag.Subjectid = new SelectList(_context.subjects, "Id", "Name");
            return View(student);

        }

        [HttpPost]
     
        public IActionResult Edit(Student s)
        {
            if (ModelState.IsValid)
            {
                _context.students.Update(s);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                return View();
            }

        }
        public IActionResult StudentsBySubject(int id)
        {
            var students = _context.students
                                   .Include(s => s.Subject)
                                   .Include(s => s.Parent)
                                   .Where(s => s.Subjectid == id)
                                   .ToList();

            return View(students);
        }

        public IActionResult Delete(int id)
        {
            return View(_context.students.Find(id));
        }


        [HttpPost, ActionName("Delete")]
        public IActionResult Delete(Student s)
        {
            
                _context.students.Remove(s);
                _context.SaveChanges();
            

            return RedirectToAction("Index");
        }
    }
}
