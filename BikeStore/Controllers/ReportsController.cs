using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using BikeStore.Models;

namespace BikeStore.Controllers
{
    public class ReportsController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();

        // -------------------------------
        // MAIN REPORT PAGE
        // -------------------------------
        public async Task<ActionResult> Index()
        {
            // --- Basic statistics ---
            ViewBag.TotalStaff = await db.staffs.CountAsync();
            ViewBag.TotalCustomers = await db.customers.CountAsync();
            ViewBag.TotalProducts = await db.products.CountAsync();

            // --- Products by brand ---
            var productsByBrand = await db.products
                .GroupBy(p => p.brand.brand_name)
                .Select(g => new { Brand = g.Key, Count = g.Count() })
                .ToListAsync();

            // --- Customers by city ---
            var customersByCity = await db.customers
                .GroupBy(c => c.city)
                .Select(g => new { City = g.Key, Count = g.Count() })
                .ToListAsync();

            // --- Chart data ---
            ViewBag.BrandLabels = productsByBrand.Select(b => b.Brand).ToArray();
            ViewBag.BrandCounts = productsByBrand.Select(b => b.Count).ToArray();
            ViewBag.CityLabels = customersByCity.Select(c => c.City ?? "Unknown").ToArray();
            ViewBag.CityCounts = customersByCity.Select(c => c.Count).ToArray();

            // --- Load saved reports for archive section ---
            var path = Server.MapPath("~/ReportsArchive/");
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            var files = new DirectoryInfo(path)
                .GetFiles()
                .OrderByDescending(f => f.CreationTime)
                .ToList();

            ViewBag.ReportFiles = files;

            return View();
        }

        // -------------------------------
        // SAVE REPORT
        // -------------------------------
        [HttpPost]
        public ActionResult SaveReport(string filename, string fileType)
        {
            if (string.IsNullOrWhiteSpace(filename) || string.IsNullOrWhiteSpace(fileType))
                return RedirectToAction("Index");

            var path = Server.MapPath("~/ReportsArchive/");
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            var fullPath = Path.Combine(path, filename + "." + fileType);

            // You can replace this with actual report content later (PDF/Excel/etc.)
            System.IO.File.WriteAllText(fullPath,
                $"BikeStore Report generated on {DateTime.Now}\n" +
                $"Staff: {db.staffs.Count()} | Customers: {db.customers.Count()} | Products: {db.products.Count()}");

            TempData["Message"] = "Report saved successfully!";
            return RedirectToAction("Index");
        }

        // -------------------------------
        // DOWNLOAD REPORT
        // -------------------------------
        public ActionResult DownloadReport(string name)
        {
            if (string.IsNullOrEmpty(name))
                return RedirectToAction("Index");

            var path = Server.MapPath("~/ReportsArchive/" + name);
            if (!System.IO.File.Exists(path))
                return HttpNotFound();

            var mimeType = "application/octet-stream";
            return File(path, mimeType, name);
        }

        // -------------------------------
        // DELETE REPORT
        // -------------------------------
        public ActionResult DeleteReport(string name)
        {
            if (string.IsNullOrEmpty(name))
                return RedirectToAction("Index");

            var path = Server.MapPath("~/ReportsArchive/" + name);
            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);

            TempData["Message"] = "Report deleted.";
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