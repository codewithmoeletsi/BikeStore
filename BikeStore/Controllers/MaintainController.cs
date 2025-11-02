using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using BikeStore.Models;

namespace BikeStore.Controllers
{
    public class MaintainVM
    {
        public System.Collections.Generic.List<staff> StaffList { get; set; }
        public System.Collections.Generic.List<customer> CustomerList { get; set; }
        public System.Collections.Generic.List<product> ProductList { get; set; }
    }

    public class MaintainController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();

        // -------------------- INDEX --------------------
        public ActionResult Index()
        {
            var vm = new MaintainVM
            {
                StaffList = db.staffs.OrderBy(s => s.first_name).ThenBy(s => s.last_name).ToList(),
                CustomerList = db.customers.OrderBy(c => c.first_name).ThenBy(c => c.last_name).ToList(),
                ProductList = db.products.Include(p => p.brand).Include(p => p.category).OrderBy(p => p.product_name).ToList()
            };
            return View(vm);
        }

        // ======================================================
        //                      STAFF
        // ======================================================

        [HttpGet]
        public ActionResult EditStaff(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var s = db.staffs.Find(id);
            if (s == null) return HttpNotFound();
            return PartialView("_EditStaffPartial", s);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditStaff(staff model)
        {
            if (!ModelState.IsValid)
                return PartialView("_EditStaffPartial", model);

            var existing = db.staffs.Find(model.staff_id);
            if (existing == null)
                return HttpNotFound();

            // ✅ Update only editable fields (not foreign keys)
            existing.first_name = model.first_name;
            existing.last_name = model.last_name;
            existing.email = model.email;
            existing.phone = model.phone;

            db.SaveChanges();
            return Json(new { success = true });
        }

        [HttpGet]
        public ActionResult DeleteStaff(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var s = db.staffs.Find(id);
            if (s == null) return HttpNotFound();
            return PartialView("_DeleteStaffPartial", s);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteStaffConfirmed(int staff_id)
        {
            var s = db.staffs.Find(staff_id);
            if (s != null)
            {
                // Optional: Handle child records (e.g. orders linked to staff)
                // For now, just remove
                db.staffs.Remove(s);
                db.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ======================================================
        //                    CUSTOMERS
        // ======================================================
        [HttpGet]
        public ActionResult EditCustomer(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var c = db.customers.Find(id);
            if (c == null) return HttpNotFound();
            return PartialView("_EditCustomerPartial", c);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCustomer(customer model)
        {
            if (!ModelState.IsValid)
                return PartialView("_EditCustomerPartial", model);

            var existing = db.customers.Find(model.customer_id);
            if (existing == null)
                return HttpNotFound();

            existing.first_name = model.first_name;
            existing.last_name = model.last_name;
            existing.email = model.email;
            existing.phone = model.phone;

            db.SaveChanges();
            return Json(new { success = true });
        }

        [HttpGet]
        public ActionResult DeleteCustomer(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var c = db.customers.Find(id);
            if (c == null) return HttpNotFound();
            return PartialView("_DeleteCustomerPartial", c);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCustomerConfirmed(int customer_id)
        {
            var c = db.customers.Find(customer_id);
            if (c != null)
            {
                db.customers.Remove(c);
                db.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ======================================================
        //                    PRODUCTS
        // ======================================================
        [HttpGet]
        public ActionResult EditProduct(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var p = db.products.Find(id);
            if (p == null) return HttpNotFound();

            ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name", p.brand_id);
            ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name", p.category_id);

            return PartialView("_EditProductPartial", p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditProduct(product model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name", model.brand_id);
                ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name", model.category_id);
                return PartialView("_EditProductPartial", model);
            }

            var existing = db.products.Find(model.product_id);
            if (existing == null)
                return HttpNotFound();

            existing.product_name = model.product_name;
            existing.brand_id = model.brand_id;
            existing.category_id = model.category_id;
            existing.model_year = model.model_year;
            existing.list_price = model.list_price;
            existing.image_path = model.image_path;

            db.SaveChanges();
            return Json(new { success = true });
        }

        [HttpGet]
        public ActionResult DeleteProduct(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var p = db.products.Find(id);
            if (p == null) return HttpNotFound();
            return PartialView("_DeleteProductPartial", p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteProductConfirmed(int product_id)
        {
            var p = db.products.Find(product_id);
            if (p != null)
            {
                db.products.Remove(p);
                db.SaveChanges();
            }
            return Json(new { success = true });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}