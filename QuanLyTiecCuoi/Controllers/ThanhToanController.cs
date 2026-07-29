using System.Linq;
using System.Web.Mvc;
using QuanLyTiecCuoi.Models;

namespace QuanLyTiecCuoi.Controllers
{
    public class ThanhToanController : Controller
    {
        private readonly QuanLytiecCuoiEntities db =
            new QuanLytiecCuoiEntities();

        // GET: ThanhToan
        public ActionResult Index()
        {
            var danhSachThanhToan = db.ThanhToans.ToList();
            return View(danhSachThanhToan);
        }

        // GET: ThanhToan/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ThanhToan/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ThanhToan collection)
        {
            if (!ModelState.IsValid)
            {
                return View(collection);
            }

            try
            {
                db.ThanhToans.Add(collection);
                db.SaveChanges();

                TempData["SuccessMessage"] =
                    "Thêm thanh toán thành công.";

                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError(
                    "",
                    "Không thể thêm thanh toán. Vui lòng kiểm tra lại dữ liệu."
                );

                return View(collection);
            }
        }

        // GET: ThanhToan/Edit/TT01
        public ActionResult Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return HttpNotFound();
            }

            var item = db.ThanhToans.Find(id);

            if (item == null)
            {
                return HttpNotFound();
            }

            return View(item);
        }

        // POST: ThanhToan/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ThanhToan collection)
        {
            if (!ModelState.IsValid)
            {
                return View(collection);
            }

            try
            {
                var entity =
                    db.ThanhToans.Find(collection.IDThanhToan);

                if (entity == null)
                {
                    return HttpNotFound();
                }
                entity.NgayTT = collection.NgayTT;
                entity.IDDatTiec = collection.IDDatTiec;
                entity.NgayThucHien = collection.NgayThucHien;
                entity.TenNV = collection.TenNV;
                entity.TenKhach = collection.TenKhach;
                entity.SĐT = collection.SĐT;
                entity.TongSL = collection.TongSL;
                entity.TongTien = collection.TongTien;
                entity.DaDatCoc = collection.DaDatCoc;
                entity.ConLai = collection.ConLai;
                entity.GhiChu = collection.GhiChu;
                entity.Tienphainopthem = collection.Tienphainopthem;
                entity.Tiengiamgia = collection.Tiengiamgia;
                entity.Tongtienkhachtra =
                    collection.Tongtienkhachtra;

                db.SaveChanges();

                TempData["SuccessMessage"] =
                    "Cập nhật thanh toán thành công.";

                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError(
                    "",
                    "Không thể cập nhật thanh toán."
                );

                return View(collection);
            }
        }

        // GET: ThanhToan/Details/TT01
        public ActionResult Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return HttpNotFound();
            }

            var item = db.ThanhToans.Find(id);

            if (item == null)
            {
                return HttpNotFound();
            }

            return View(item);
        }

        // GET: ThanhToan/Delete/TT01
        public ActionResult Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return HttpNotFound();
            }

            var item = db.ThanhToans.Find(id);

            if (item == null)
            {
                return HttpNotFound();
            }

            return View(item);
        }

        // POST: ThanhToan/Delete
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            var item = db.ThanhToans.Find(id);

            if (item != null)
            {
                db.ThanhToans.Remove(item);
                db.SaveChanges();

                TempData["SuccessMessage"] =
                    "Xóa thanh toán thành công.";
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
