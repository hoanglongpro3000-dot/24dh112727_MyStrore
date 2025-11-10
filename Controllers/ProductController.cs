using _24dh112727_MyStrore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;


namespace _24dh112727_MyStrore.Controllers
{
    public class ProductController : Controller
    {
        private readonly MyStroreEntities db = new MyStroreEntities(); // đổi tên nếu context khác
        public ActionResult Index()
        {
            return View();
        }
        // GET: /Product/Details/5
        public ActionResult Details(int id)
        {
            // Eager load Category
            var product = db.Set<Product>()
                            .Include(p => p.Category)          // nếu báo lỗi compile, đổi sang .Include("Category")
                            .FirstOrDefault(p => p.ProductID == id);

            if (product == null)
                return HttpNotFound();

            // (Tuỳ chọn) Gợi ý sản phẩm liên quan cùng danh mục
            ViewBag.Related = db.Set<Product>()
                                .Where(x => x.CategoryID == product.CategoryID && x.ProductID != id)
                                .OrderByDescending(x => x.ProductID)
                                .Take(8)
                                .ToList();

            return View(product); // View mạnh kiểu Product
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}


