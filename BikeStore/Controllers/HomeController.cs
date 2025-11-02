using BikeStore.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BikeStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();

        // -------------------------------
        // HOME PAGE
        // -------------------------------
        public async Task<ActionResult> Index(string searchTerm)
        {
            // Build ViewModel
            var vm = new HomeVM
            {
                StaffList = await db.staffs.ToListAsync(),
                CustomerList = await db.customers.ToListAsync(),
                ProductList = await db.products
                    .Include(p => p.brand)
                    .Include(p => p.category)
                    .ToListAsync(),
                SearchTerm = searchTerm
            };

            // Optional search
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var term = searchTerm.ToLower();

                vm.StaffList = vm.StaffList
                    .Where(s => (s.first_name + " " + s.last_name).ToLower().Contains(term))
                    .ToList();

                vm.CustomerList = vm.CustomerList
                    .Where(c => (c.first_name + " " + c.last_name).ToLower().Contains(term))
                    .ToList();

                vm.ProductList = vm.ProductList
                    .Where(p => p.product_name.ToLower().Contains(term))
                    .ToList();
            }

            // ✅ Populate filter dropdowns for Products
            ViewBag.BrandList = db.brands
                .Select(b => new SelectListItem
                {
                    Value = b.brand_id.ToString(),
                    Text = b.brand_name
                })
                .ToList();

            ViewBag.CategoryList = db.categories
                .Select(c => new SelectListItem
                {
                    Value = c.category_id.ToString(),
                    Text = c.category_name
                })
                .ToList();

            return View(vm);
        }

        // -------------------------------
        // CREATE STAFF
        // -------------------------------
        [HttpGet]
        public ActionResult CreateStaff()
        {
            return PartialView("_CreateStaffPartial", new staff());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateStaff(staff newStaff)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                Response.StatusCode = 400;
                return Content("Invalid staff model: " + errors);
            }

            try
            {
                // Default safe values in case DB requires them
                newStaff.active = 1;
                newStaff.store_id = db.stores.FirstOrDefault()?.store_id ?? 1;

                db.staffs.Add(newStaff);
                await db.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Content("Error saving staff: " + ex.Message);
            }
        }

        // -------------------------------
        // CREATE CUSTOMER
        // -------------------------------
        [HttpGet]
        public ActionResult CreateCustomer()
        {
            return PartialView("_CreateCustomerPartial", new customer());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateCustomer(customer newCustomer)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                Response.StatusCode = 400;
                return Content("Invalid customer model: " + errors);
            }

            try
            {
                db.customers.Add(newCustomer);
                await db.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Content("Error saving customer: " + ex.Message);
            }
        }

        // -------------------------------
        // FILTER PRODUCTS
        // -------------------------------
        [HttpGet]
        public async Task<ActionResult> FilterProducts(int? brandId, int? categoryId)
        {
            var products = db.products
                .Include(p => p.brand)
                .Include(p => p.category)
                .AsQueryable();

            if (brandId.HasValue)
                products = products.Where(p => p.brand_id == brandId.Value);
            if (categoryId.HasValue)
                products = products.Where(p => p.category_id == categoryId.Value);

            var filtered = await products.ToListAsync();
            return PartialView("_ProductTablePartial", filtered);
        }

        // -------------------------------
        // DEFAULT PAGES
        // -------------------------------
        public ActionResult About()
        {
            ViewBag.Message = "About BikeStore Application.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Contact Page.";
            return View();
        }
    }
}
