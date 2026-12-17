using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HouseHold_1218.Data;
using HouseHold_1218.Models;

namespace HouseHold_1218.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Payments
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Payment
                .Include(p => p.IncomeCategoryNavigation)
                .Include(p => p.IncomeTypeNavigation)
                .Include(p => p.PaymentMethodNavigation)
                .Include(p => p.PaymentTypeNavigation)
                .Include(p => p.SubjectNameNavigation);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Payments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var payment = await _context.Payment
                .Include(p => p.IncomeCategoryNavigation)
                .Include(p => p.IncomeTypeNavigation)
                .Include(p => p.PaymentMethodNavigation)
                .Include(p => p.PaymentTypeNavigation)
                .Include(p => p.SubjectNameNavigation)
                .FirstOrDefaultAsync(m => m.PaymentId == id);
            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }

        // GET: Payments/Create
        public IActionResult Create()
        {
            ViewData["IncomeCategoryId"] = new SelectList(_context.IncomeCategory, "IncomeCategoryId", "IncomeCategoryId");
            ViewData["IncomeTypeId"] = new SelectList(_context.IncomeType, "IncomeTypeId", "IncomeTypeId");
            ViewData["PaymentMethodId"] = new SelectList(_context.PaymentMethod, "PaymentMethodId", "MethodName");
            ViewData["PaymentTypeId"] = new SelectList(_context.PaymentType, "PaymentTypeId", "TypeName");
            ViewData["SubjectNameId"] = new SelectList(_context.SubjectName, "SubjectNameId", "SubjectNameId");
            return View();
        }

        // POST: Payments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PaymentId,Posted,InOut,SubjectNameId,ItemName,PaymentName,PaymentTypeId,PaymentMethodId,IncomeCategoryId,IncomeTypeId,Amount")] Payment payment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(payment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IncomeCategoryId"] = new SelectList(_context.IncomeCategory, "IncomeCategoryId", "IncomeCategoryId", payment.IncomeCategoryId);
            ViewData["IncomeTypeId"] = new SelectList(_context.IncomeType, "IncomeTypeId", "IncomeTypeId", payment.IncomeTypeId);
            ViewData["PaymentMethodId"] = new SelectList(_context.PaymentMethod, "PaymentMethodId", "MethodName", payment.PaymentMethodId);
            ViewData["PaymentTypeId"] = new SelectList(_context.PaymentType, "PaymentTypeId", "TypeName", payment.PaymentTypeId);
            ViewData["SubjectNameId"] = new SelectList(_context.SubjectName, "SubjectNameId", "SubjectNameId", payment.SubjectNameId);
            return View(payment);
        }

        // GET: Payments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var payment = await _context.Payment.FindAsync(id);
            if (payment == null)
            {
                return NotFound();
            }
            ViewData["IncomeCategoryId"] = new SelectList(_context.IncomeCategory, "IncomeCategoryId", "IncomeCategoryId", payment.IncomeCategoryId);
            ViewData["IncomeTypeId"] = new SelectList(_context.IncomeType, "IncomeTypeId", "IncomeTypeId", payment.IncomeTypeId);
            ViewData["PaymentMethodId"] = new SelectList(_context.PaymentMethod, "PaymentMethodId", "MethodName", payment.PaymentMethodId);
            ViewData["PaymentTypeId"] = new SelectList(_context.PaymentType, "PaymentTypeId", "TypeName", payment.PaymentTypeId);
            ViewData["SubjectNameId"] = new SelectList(_context.SubjectName, "SubjectNameId", "SubjectNameId", payment.SubjectNameId);
            return View(payment);
        }

        // POST: Payments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PaymentId,Posted,InOut,SubjectNameId,ItemName,PaymentName,PaymentTypeId,PaymentMethodId,IncomeCategoryId,IncomeTypeId,Amount")] Payment payment)
        {
            if (id != payment.PaymentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(payment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PaymentExists(payment.PaymentId))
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
            ViewData["IncomeCategoryId"] = new SelectList(_context.IncomeCategory, "IncomeCategoryId", "IncomeCategoryId", payment.IncomeCategoryId);
            ViewData["IncomeTypeId"] = new SelectList(_context.IncomeType, "IncomeTypeId", "IncomeTypeId", payment.IncomeTypeId);
            ViewData["PaymentMethodId"] = new SelectList(_context.PaymentMethod, "PaymentMethodId", "MethodName", payment.PaymentMethodId);
            ViewData["PaymentTypeId"] = new SelectList(_context.PaymentType, "PaymentTypeId", "TypeName", payment.PaymentTypeId);
            ViewData["SubjectNameId"] = new SelectList(_context.SubjectName, "SubjectNameId", "SubjectNameId", payment.SubjectNameId);
            return View(payment);
        }

        // GET: Payments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var payment = await _context.Payment
                .Include(p => p.IncomeCategoryNavigation)
                .Include(p => p.IncomeTypeNavigation)
                .Include(p => p.PaymentMethodNavigation)
                .Include(p => p.PaymentTypeNavigation)
                .Include(p => p.SubjectNameNavigation)
                .FirstOrDefaultAsync(m => m.PaymentId == id);
            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }

        // POST: Payments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payment = await _context.Payment.FindAsync(id);
            if (payment != null)
            {
                _context.Payment.Remove(payment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PaymentExists(int id)
        {
            return _context.Payment.Any(e => e.PaymentId == id);
        }
    }
}
