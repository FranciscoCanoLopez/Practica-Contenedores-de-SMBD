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
    public class OrderDetailsController : Controller
    {
        private readonly SqlServerStoreContext _sqlContext;
        private readonly MariaDbStoreContext _mariaContext;
        private DbContext _context;

        public OrderDetailsController(SqlServerStoreContext sqlContext, MariaDbStoreContext mariaContext)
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

        // GET: OrderDetails
        public async Task<IActionResult> Index()
        {
            SetContext();

            var orderDetails = _context.Set<OrderDetail>()
                .Include(o => o.Order)
                .Include(o => o.Product);

            return View(await orderDetails.ToListAsync());
        }

        // GET: OrderDetails/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            SetContext();

            if (id == null)
                return NotFound();

            var orderDetail = await _context.Set<OrderDetail>()
                .Include(o => o.Order)
                .Include(o => o.Product)
                .FirstOrDefaultAsync(m => m.OrderDetailId == id);

            if (orderDetail == null)
                return NotFound();

            return View(orderDetail);
        }

        // GET: OrderDetails/Create
        public IActionResult Create()
        {
            SetContext();

            ViewData["OrderId"] = new SelectList(
                _context.Set<Order>(), "OrderId", "OrderId");

            ViewData["ProductId"] = new SelectList(
                _context.Set<Product>(), "ProductId", "ProductId");

            return View();
        }

        // POST: OrderDetails/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderDetail orderDetail)
        {
            SetContext();

            if (ModelState.IsValid)
            {
                _context.Add(orderDetail);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["OrderId"] = new SelectList(
                _context.Set<Order>(), "OrderId", "OrderId", orderDetail.OrderId);

            ViewData["ProductId"] = new SelectList(
                _context.Set<Product>(), "ProductId", "ProductId", orderDetail.ProductId);

            return View(orderDetail);
        }

        // GET: OrderDetails/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            SetContext();

            if (id == null)
                return NotFound();

            var orderDetail = await _context.Set<OrderDetail>().FindAsync(id);

            if (orderDetail == null)
                return NotFound();

            ViewData["OrderId"] = new SelectList(
                _context.Set<Order>(), "OrderId", "OrderId", orderDetail.OrderId);

            ViewData["ProductId"] = new SelectList(
                _context.Set<Product>(), "ProductId", "ProductId", orderDetail.ProductId);

            return View(orderDetail);
        }

        // POST: OrderDetails/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OrderDetail orderDetail)
        {
            SetContext();

            if (id != orderDetail.OrderDetailId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(orderDetail);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderDetailExists(orderDetail.OrderDetailId))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["OrderId"] = new SelectList(
                _context.Set<Order>(), "OrderId", "OrderId", orderDetail.OrderId);

            ViewData["ProductId"] = new SelectList(
                _context.Set<Product>(), "ProductId", "ProductId", orderDetail.ProductId);

            return View(orderDetail);
        }

        // GET: OrderDetails/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            SetContext();

            if (id == null)
                return NotFound();

            var orderDetail = await _context.Set<OrderDetail>()
                .Include(o => o.Order)
                .Include(o => o.Product)
                .FirstOrDefaultAsync(m => m.OrderDetailId == id);

            if (orderDetail == null)
                return NotFound();

            return View(orderDetail);
        }

        // POST: OrderDetails/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            SetContext();

            var orderDetail = await _context.Set<OrderDetail>().FindAsync(id);

            if (orderDetail != null)
                _context.Remove(orderDetail);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool OrderDetailExists(int id)
        {
            SetContext();
            return _context.Set<OrderDetail>().Any(e => e.OrderDetailId == id);
        }
    }
}