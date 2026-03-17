using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DALFoods;
using FoodModels;
using Microsoft.AspNetCore.Authorization;

namespace FoodDileveryApp.Controllers
{
    [Authorize]
    public class ProductSoldsController : Controller
    {
        private readonly FoodContext _context;

        public ProductSoldsController(FoodContext context)
        {
            _context = context;
        }

        // GET: ProductSolds
        public async Task<IActionResult> Index()
        {
            return View(await _context.productsolds.ToListAsync());
        }

        // GET: ProductSolds/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productSold = await _context.productsolds
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (productSold == null)
            {
                return NotFound();
            }

            return View(productSold);
        }

        // GET: ProductSolds/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ProductSolds/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,SaleId,Qty,TotalProductAmount,Status")] ProductSold productSold)
        {
            if (ModelState.IsValid)
            {
                _context.Add(productSold);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(productSold);
        }

        // GET: ProductSolds/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productSold = await _context.productsolds.FindAsync(id);
            if (productSold == null)
            {
                return NotFound();
            }
            return View(productSold);
        }

        // POST: ProductSolds/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductId,SaleId,Qty,TotalProductAmount,Status")] ProductSold productSold)
        {
            if (id != productSold.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(productSold);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductSoldExists(productSold.ProductId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(productSold);
        }

        // GET: ProductSolds/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productSold = await _context.productsolds
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (productSold == null)
            {
                return NotFound();
            }

            return View(productSold);
        }

        // POST: ProductSolds/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var productSold = await _context.productsolds.FindAsync(id);
            if (productSold != null)
            {
                _context.productsolds.Remove(productSold);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductSoldExists(int id)
        {
            return _context.productsolds.Any(e => e.ProductId == id);
        }
    }
}
