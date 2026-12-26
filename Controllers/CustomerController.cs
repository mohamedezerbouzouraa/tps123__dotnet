using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp2526.Controllers
{
    public class CustomerController : Controller
    {
        private readonly RentalDbContext _db;

        public CustomerController(RentalDbContext db) => _db = db;

        public async Task<IActionResult> Index(bool light = false)
        {
            List<CustomerListItem> model;

            if (light)
            {
                var query = _db.Customers
                    .AsNoTracking()
                    .OrderBy(c => c.Name)
                    .Select(c => new CustomerListItem
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Email = c.Email,
                        MembershipName = c.MembershipType!.Name,
                        DiscountPercent = c.MembershipType!.DiscountPercent
                    });

                Console.WriteLine(query.ToQueryString());
                model = await query.ToListAsync();
            }
            else
            {
                var query = _db.Customers
                    .AsNoTracking()
                    .Include(c => c.MembershipType)
                    .OrderBy(c => c.Name);

                Console.WriteLine(query.ToQueryString());
                var customers = await query.ToListAsync();

                model = customers.Select(c => new CustomerListItem
                {
                    Id = c.Id,
                    Name = c.Name,
                    Email = c.Email,
                    MembershipName = c.MembershipType?.Name ?? string.Empty,
                    DiscountPercent = c.MembershipType?.DiscountPercent ?? 0
                }).ToList();
            }

            ViewBag.Light = light;
            return View(model);
        }

        public IActionResult Create()
        {
            LoadMemberships();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Customer c)
        {
            if (!ModelState.IsValid)
            {
                LoadMemberships();
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return View(c);
            }

            _db.Customers.Add(c);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult CustomerDetails(int id)
        {
            var customer = StaticData.Customers.FirstOrDefault(c => c.Id == id);
            if (customer == null)
            {
                return Content("Client introuvable");
            }

            return Content(customer.Name);
        }

        private void LoadMemberships()
        {
            ViewBag.Memberships = _db.MembershipTypes
                .AsNoTracking()
                .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() })
                .ToList();
        }
    }
}
