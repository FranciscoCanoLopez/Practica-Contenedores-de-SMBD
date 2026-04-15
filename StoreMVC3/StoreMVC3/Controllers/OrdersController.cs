using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StoreMVC3.Models;

namespace StoreMVC3.Controllers
{
    public class OrdersController : Controller
    {
        private readonly SqlServerStoreContext _sqlContext;
        private readonly MariaDbStoreContext _mariaContext;
        private DbContext _context;

        public OrdersController(SqlServerStoreContext sqlContext, MariaDbStoreContext mariaContext)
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

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            SetContext();

            var orders = _context.Set<Order>()
                .Include(o => o.Customer);

            return View(await orders.ToListAsync());
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            SetContext();

            if (id == null)
                return NotFound();

            var order = await _context.Set<Order>()
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(m => m.OrderId == id);

            if (order == null)
                return NotFound();

            return View(order);
        }

        // GET: Orders/Create
        public IActionResult Create()
        {
            SetContext();

            ViewData["CustomerId"] = new SelectList(
                _context.Set<Customer>(), "CustomerId", "CustomerId");

            return View();
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Order order)
        {
            SetContext();

            if (ModelState.IsValid)
            {
                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["CustomerId"] = new SelectList(
                _context.Set<Customer>(), "CustomerId", "CustomerId", order.CustomerId);

            return View(order);
        }

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            SetContext();

            if (id == null)
                return NotFound();

            var order = await _context.Set<Order>().FindAsync(id);

            if (order == null)
                return NotFound();

            ViewData["CustomerId"] = new SelectList(
                _context.Set<Customer>(), "CustomerId", "CustomerId", order.CustomerId);

            return View(order);
        }

        // POST: Orders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Order order)
        {
            SetContext();

            if (id != order.OrderId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.OrderId))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["CustomerId"] = new SelectList(
                _context.Set<Customer>(), "CustomerId", "CustomerId", order.CustomerId);

            return View(order);
        }

        // GET: Orders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            SetContext();

            if (id == null)
                return NotFound();

            var order = await _context.Set<Order>()
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(m => m.OrderId == id);

            if (order == null)
                return NotFound();

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            SetContext();

            var order = await _context.Set<Order>().FindAsync(id);

            if (order != null)
                _context.Remove(order);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(int id)
        {
            SetContext();
            return _context.Set<Order>().Any(e => e.OrderId == id);
        }
    }
}