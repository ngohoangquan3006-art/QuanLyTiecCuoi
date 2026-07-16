using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QuanLyTiecCuoi.Models;

namespace QuanLyTiecCuoi.Controllers
{
    public class Menu_DVController : Controller
    {
        private QuanLytiecCuoiEntities db = new QuanLytiecCuoiEntities();

        // GET: Menu_DV
        public ActionResult Index(string filter)
        {
            var products = db.Menu_DV.AsQueryable();

            switch (filter)
            {
                case "duoi2":
                    products = products.Where(x => x.DonGia < 2000000);
                    break;

                case "duoi4":
                    products = products.Where(x => x.DonGia < 4000000);
                    break;

                case "4-6":
                    products = products.Where(x => x.DonGia >= 4000000 && x.DonGia <= 6000000);
                    break;

                case "6-8":
                    products = products.Where(x => x.DonGia > 6000000 && x.DonGia <= 8000000);
                    break;

                case "tren8":
                    products = products.Where(x => x.DonGia > 8000000);
                    break;
            }

            return View(products.ToList());
        }

        // GET: Menu_DV/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Menu_DV menu_DV = db.Menu_DV.Find(id);
            if (menu_DV == null)
            {
                return HttpNotFound();
            }
            return View(menu_DV);
        }

        // GET: Menu_DV/Create
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Menu_DV menu_DV, HttpPostedFileBase fileAnh)
        {
            if (ModelState.IsValid)
            {
                if (fileAnh != null && fileAnh.ContentLength > 0)
                {
                    string fileName = System.IO.Path.GetFileName(fileAnh.FileName);
                    string path = Server.MapPath("~/Content/images/" + fileName);

                    fileAnh.SaveAs(path);
                    menu_DV.HinhAnh = fileName;
                }

                db.Menu_DV.Add(menu_DV);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(menu_DV);
        }

        // GET: Menu_DV/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Menu_DV menu_DV = db.Menu_DV.Find(id);
            if (menu_DV == null)
            {
                return HttpNotFound();
            }
            return View(menu_DV);
        }

        // POST: Menu_DV/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Menu_DV menu_DV, HttpPostedFileBase fileAnh)
        {
            if (ModelState.IsValid)
            {
                var menuCu = db.Menu_DV.Find(menu_DV.MaMenu_DV);

                if (menuCu == null)
                {
                    return HttpNotFound();
                }

                // Nếu có upload ảnh mới
                if (fileAnh != null && fileAnh.ContentLength > 0)
                {
                    string fileName = System.IO.Path.GetFileName(fileAnh.FileName);
                    string path = Server.MapPath("~/Content/images/" + fileName);

                    fileAnh.SaveAs(path);
                    menuCu.HinhAnh = fileName;
                }

                // Cập nhật thông tin khác
                menuCu.TenMenu_DV = menu_DV.TenMenu_DV;
                menuCu.MoTa = menu_DV.MoTa;
                menuCu.DonGia = menu_DV.DonGia;
                menuCu.GiamGia = menu_DV.GiamGia;

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(menu_DV);
        }

        // POST: Menu_DV/Delete/5
        public ActionResult Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var menu_DV = db.Menu_DV.FirstOrDefault(x => x.MaMenu_DV == id);

            if (menu_DV == null)
            {
                return HttpNotFound();
            }

            return View(menu_DV);
        }

        // POST: Menu_DV/Delete/SP04
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string MaMenu_DV)
        {
            var menu_DV = db.Menu_DV.FirstOrDefault(x => x.MaMenu_DV == MaMenu_DV);

            if (menu_DV != null)
            {
                db.Menu_DV.Remove(menu_DV);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
