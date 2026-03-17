using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class ParentController : Controller
    {

        private readonly StudentContext _context;
        public ParentController(StudentContext context)
        {
            _context = context;
        }


        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(Parent p)
        {
            if (ModelState.IsValid)
            {
                _context.parents.Add(p);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(p);
        }

        public IActionResult Index()
        {
            var parents = _context.parents.ToList();
            return View(parents);
        }
        public IActionResult Edit(int id)
        {
            return View(_context.parents.Find(id));
        }
        [HttpPost]
        public IActionResult Edit(Parent s)
        {
            if (ModelState.IsValid) {

                _context.parents.Update(s);
                _context.SaveChanges();
                return RedirectToAction("Index");

            }
            else {
                return View();

            }
        }
        public IActionResult Delete(int id)
        {
            var parent = _context.parents.Find(id);

            if (parent == null)
                return NotFound();

            return View(parent);
        }
        [HttpPost , ActionName("Delete")]
        public IActionResult Delete(Parent p)
        {
           

        
            
                _context.parents.Remove(p);
                _context.SaveChanges();
            

            return RedirectToAction("Index");
        }
    

    }
}
    
