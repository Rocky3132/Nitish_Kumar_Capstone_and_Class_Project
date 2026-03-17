using Microsoft.AspNetCore.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class AdminController : Controller
    {
        private readonly StudentContext _context;

        public AdminController(StudentContext context)
        {
            _context = context;
        }

       
        public IActionResult Index()
        {
            var admins = _context.admins.ToList();
            return View(admins);
        }

       
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        
        public IActionResult Create(Admin a)
        {
            if (ModelState.IsValid)
            {
                _context.admins.Add(a);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                return View(a);
            }

         
        }

     
        public IActionResult Edit(int id)
        {
             return View( _context.admins.Find(id));

            

         
        }

        [HttpPost]
      
        public IActionResult Edit(Admin a)
        {
            if (ModelState.IsValid)
            {
                _context.admins.Update(a);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(a);
        }

       
        public IActionResult Delete(int id)
        {
           return View( _context.admins.Find(id));

           

            
        }

        [HttpPost]
    
        public IActionResult Delete(Admin a)
        {
           

          
            
                _context.admins.Remove(a);
                _context.SaveChanges();
            

            return RedirectToAction("Index");
        }
    }
}
