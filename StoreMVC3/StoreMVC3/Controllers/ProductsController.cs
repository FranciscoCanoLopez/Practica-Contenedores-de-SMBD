using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreMVC3.Models;

namespace StoreMVC3.Controllers
{
    public class ProductsController : Controller
    {
        private readonly SqlServerStoreContext _sqlContext;
        private readonly MariaDbStoreContext _mariaContext;
        private DbContext _context;

        public ProductsController(SqlServerStoreContext sqlContext, MariaDbStoreContext mariaContext)
        {
            _sqlContext = sqlContext;
            _mariaContext = mariaContext;
        }

        private void SetContext()
        {
            var db = HttpContext.Session.GetString("Database");

            if (db == "maria")
                _context = _mariaContext;
            else
                _context = _sqlContext;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            SetContext();
            return View(await _context.Set<Product>().ToListAsync());
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            SetContext();

            if (id == null)
                return NotFound();

            var product = await _context.Set<Product>()
                .FirstOrDefaultAsync(m => m.ProductId == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            SetContext();
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            SetContext();

            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(product);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            SetContext();

            if (id == null)
                return NotFound();

            var product = await _context.Set<Product>().FindAsync(id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            SetContext();

            if (id != product.ProductId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ProductId))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(product);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            SetContext();

            if (id == null)
                return NotFound();

            var product = await _context.Set<Product>()
                .FirstOrDefaultAsync(m => m.ProductId == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            SetContext();

            var product = await _context.Set<Product>().FindAsync(id);

            if (product != null)
                _context.Remove(product);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            SetContext();
            return _context.Set<Product>().Any(e => e.ProductId == id);
        }
    }
}