using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PuestoDeVentas.UI.Controllers
{
    public class AperturaDeCajaController : Controller
    {
        // GET: AperturaDeCajaController
        public ActionResult Index()
        {
            return View();
        }

        // GET: AperturaDeCajaController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AperturaDeCajaController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AperturaDeCajaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AperturaDeCajaController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AperturaDeCajaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AperturaDeCajaController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AperturaDeCajaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
