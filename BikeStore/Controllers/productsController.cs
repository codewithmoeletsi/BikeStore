using System;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using BikeStore.Models;

namespace BikeStore.Controllers
{
    public class ProductsController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();

        // -------------------------------
        // GET: Products
        // -------------------------------
        public async Task<ActionResult> Index()
        {
            var products = db.products.Include(p => p.brand).Include(p => p.category).ToList();

            // Ensure placeholder for any missing or invalid image
            foreach (var p in products)
            {
                if (string.IsNullOrEmpty(p.image_path))
                    p.image_path = "~/Images/placeholder.jpg";
            }

            return View(products);
        }

        // -------------------------------
        // DETAILS
        // -------------------------------
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var product = await db.products.FindAsync(id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // -------------------------------
        // CREATE
        // -------------------------------
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name");
            ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "product_id,product_name,brand_id,category_id,model_year,list_price,image_path")] product product)
        {
            // Replace commas with dots for decimal conversion
            if (!string.IsNullOrEmpty(product.list_price.ToString()))
            {
                try
                {
                    string fixedPrice = product.list_price.ToString().Replace(",", ".");
                    product.list_price = Convert.ToDecimal(fixedPrice, CultureInfo.InvariantCulture);
                }
                catch { }
            }

            if (ModelState.IsValid)
            {
                // Ensure placeholder for missing image
                if (string.IsNullOrEmpty(product.image_path))
                    product.image_path = "~/Images/placeholder.jpg";

                db.products.Add(product);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name", product.brand_id);
            ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name", product.category_id);
            return View(product);
        }

        // -------------------------------
        // EDIT
        // -------------------------------
        [HttpGet]
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var product = await db.products.FindAsync(id);
            if (product == null)
                return HttpNotFound();

            ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name", product.brand_id);
            ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name", product.category_id);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "product_id,product_name,brand_id,category_id,model_year,list_price,image_path")] product product)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Convert list_price safely (handle comma or dot)
                    string fixedPrice = product.list_price.ToString().Replace(",", ".");
                    product.list_price = Convert.ToDecimal(fixedPrice, CultureInfo.InvariantCulture);

                    // Ensure placeholder if empty
                    if (string.IsNullOrEmpty(product.image_path))
                        product.image_path = "~/Images/placeholder.jpg";

                    db.Entry(product).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error saving product: " + ex.Message);
                }
            }

            ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name", product.brand_id);
            ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name", product.category_id);
            return View(product);
        }

        // -------------------------------
        // DELETE
        // -------------------------------
        [HttpGet]
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var product = await db.products.FindAsync(id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var product = await db.products.FindAsync(id);
            db.products.Remove(product);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
