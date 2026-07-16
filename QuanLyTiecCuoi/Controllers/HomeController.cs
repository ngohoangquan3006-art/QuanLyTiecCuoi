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
    public class HomeController : Controller
    {
        private QuanLytiecCuoiEntities db = new QuanLytiecCuoiEntities();

        public ActionResult Index()
        {
            var sanPham = db.Menu_DV
                            .OrderByDescending(x => x.MaMenu_DV)
                            .ToList();

            return View(sanPham);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult ProductDetail(string id)
        {
            var sp = db.Menu_DV.FirstOrDefault(x => x.MaMenu_DV == id);

            if (sp == null)
            {
                return HttpNotFound();
            }

            return View(sp);
        }
    }
}