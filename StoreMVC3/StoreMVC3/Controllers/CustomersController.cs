using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreMVC3.Models;

namespace StoreMVC3.Controllers
{
    public class CustomersController : Controller
    {
        private readonly SqlServerStoreContext _sqlContext;
        private readonly MariaDbStoreContext _mariaContext;
        private DbContext _context;

        public CustomersController(SqlServerStoreContext sqlContext, MariaDbStoreContext mariaContext)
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

        // GET: Customers
        public async Task<IActionResult> Index()
        {
            SetContext();
            var customers = await _context.Set<Customer>().ToListAsync();
            return View(customers);
        }

        // GET: Customers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            SetContext();

            if (id == null)
                return NotFound();

            var customer = await _context.Set<Customer>()
                .FirstOrDefaultAsync(m => m.CustomerId == id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }

        // GET: Customers/Create
        public IActionResult Create()
        {
            SetContext();
            return View();
        }

        // POST: Customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            SetContext();

            if (ModelState.IsValid)
            {
                _context.Add(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(customer);
        }

        // GET: Customers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            SetContext();

            if (id == null)
                return NotFound();

            var customer = await _context.Set<Customer>().FindAsync(id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }

        // POST: Customers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            SetContext();

            if (id != customer.CustomerId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customer.CustomerId))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(customer);
        }

        // GET: Customers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            SetContext();

            if (id == null)
                return NotFound();

            var customer = await _context.Set<Customer>()
                .FirstOrDefaultAsync(m => m.CustomerId == id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }

        // POST: Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            SetContext();

            var customer = await _context.Set<Customer>().FindAsync(id);

            if (customer != null)
                _context.Remove(customer);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool CustomerExists(int id)
        {
            SetContext();
            return _context.Set<Customer>().Any(e => e.CustomerId == id);
        }
    }
}